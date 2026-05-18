using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System;

namespace SampleTest.Utilities
{
    public static class ConfigReader
    {
        private static readonly IConfigurationRoot Configuration;

        static ConfigReader()
        {
            var environment =
                Environment.GetEnvironmentVariable("TEST_ENV")
                ?? TestContext.Parameters.Get("TEST_ENV", "Default");

            var basePath = AppContext.BaseDirectory;

            Configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("Core/Config/appsettings.json", optional: false)
                .AddJsonFile($"Core/Config/appsettings.{environment}.json", optional: true)
                .Build();

            // Debug (keep for now)
            Console.WriteLine($"[ConfigReader] ENV = {environment}");
            Console.WriteLine($"[ConfigReader] BaseUrl = {Configuration["BaseUrl"]}");
        }

        public static string BaseUrl =>
            Configuration["BaseUrl"]
            ?? throw new Exception("BaseUrl not found in config");

        public static string Email =>
            Configuration["Credentials:Email"]
            ?? throw new Exception("Email not found in config");

        public static string Password =>
            Configuration["Credentials:Password"]
            ?? throw new Exception("Password not found in config");
    }
}