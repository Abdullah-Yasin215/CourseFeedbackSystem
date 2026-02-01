using Abp.Modules;
using Abp.Reflection.Extensions;
using CourseFeedbackSystem.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace CourseFeedbackSystem.Web.Host.Startup
{
    [DependsOn(
       typeof(CourseFeedbackSystemWebCoreModule))]
    public class CourseFeedbackSystemWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public CourseFeedbackSystemWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(CourseFeedbackSystemWebHostModule).GetAssembly());
        }
    }
}

