using Abp.UI;
using Abp.Web.Models;
using CourseFeedbackSystem.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CourseFeedbackSystem.Controllers
{
    [Route("api/[controller]/[action]")]
    public class UploadController : CourseFeedbackSystemControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost]
        public async Task<JsonResult> UploadFile()
        {
            try
            {
                var file = Request.Form.Files.FirstOrDefault();

                if (file == null)
                {
                    throw new UserFriendlyException("File is empty!");
                }

                if (file.Length > 5242880) // 5MB
                {
                    throw new UserFriendlyException("File size exceeds limit!");
                }

                var validExtensions = new[] { ".pdf", ".jpg", ".png" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!validExtensions.Contains(extension))
                {
                    throw new UserFriendlyException("Invalid file type! Only PDF, JPG, PNG allowed.");
                }

                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return full URL if possible or relative path
                var relativePath = "/uploads/" + uniqueFileName;

                return Json(new AjaxResponse(new { fileName = relativePath }));
            }
            catch (UserFriendlyException ex)
            {
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
            catch (Exception ex)
            {
                Logger.Error("File Upload Error", ex);
                return Json(new AjaxResponse(new ErrorInfo("Internal Server Error")));
            }
        }
    }
}
