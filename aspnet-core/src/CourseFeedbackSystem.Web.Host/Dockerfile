FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/Course-Feedback-Management-System.Web.Host/Course-Feedback-Management-System.Web.Host.csproj", "src/Course-Feedback-Management-System.Web.Host/"]
COPY ["src/Course-Feedback-Management-System.Web.Core/Course-Feedback-Management-System.Web.Core.csproj", "src/Course-Feedback-Management-System.Web.Core/"]
COPY ["src/Course-Feedback-Management-System.Application/Course-Feedback-Management-System.Application.csproj", "src/Course-Feedback-Management-System.Application/"]
COPY ["src/Course-Feedback-Management-System.Core/Course-Feedback-Management-System.Core.csproj", "src/Course-Feedback-Management-System.Core/"]
COPY ["src/Course-Feedback-Management-System.EntityFrameworkCore/Course-Feedback-Management-System.EntityFrameworkCore.csproj", "src/Course-Feedback-Management-System.EntityFrameworkCore/"]
WORKDIR "/src/src/Course-Feedback-Management-System.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/Course-Feedback-Management-System.Web.Host", "src/Course-Feedback-Management-System.Web.Host"]
COPY ["src/Course-Feedback-Management-System.Web.Core", "src/Course-Feedback-Management-System.Web.Core"]
COPY ["src/Course-Feedback-Management-System.Application", "src/Course-Feedback-Management-System.Application"]
COPY ["src/Course-Feedback-Management-System.Core", "src/Course-Feedback-Management-System.Core"]
COPY ["src/Course-Feedback-Management-System.EntityFrameworkCore", "src/Course-Feedback-Management-System.EntityFrameworkCore"]
WORKDIR "/src/src/Course-Feedback-Management-System.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "Course-Feedback-Management-System.Web.Host.dll"]
