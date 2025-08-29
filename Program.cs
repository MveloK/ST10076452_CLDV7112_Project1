using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Azure.Storage.Queues;
using Azure.Data.Tables;
using Azure.Storage.Files.Shares;
using Azure.Storage.Blobs;
using CLDV7112_Proj1_ST10076452.Data;
using System;

var builder = WebApplication.CreateBuilder(args);

// Load configuration from appsettings.json
ConfigurationManager configuration = builder.Configuration;

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// SQL Server DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
  options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

// Get Azure Storage connection string and service names from appsettings.json
var azureStorageConnectionString = configuration.GetSection("AzureStorage:ConnectionString").Value;
var customerTableName = configuration.GetSection("AzureStorage:CustomerTableName").Value;
var productTableName = configuration.GetSection("AzureStorage:ProductTableName").Value;
var queueName = configuration.GetSection("AzureStorage:QueueName").Value;
var blobContainerName = configuration.GetSection("AzureStorage:BlobContainerName").Value;
var fileShareName = configuration.GetSection("AzureStorage:FileShareName").Value;

builder.Services.AddSingleton(x => new TableServiceClient(azureStorageConnectionString));

// Register Queue Client
builder.Services.AddSingleton(x =>
{
    Console.WriteLine("[Program] Creating QueueClient...");
    return new QueueClient(azureStorageConnectionString, queueName);
});

// Register Blob Service Client
builder.Services.AddSingleton(x =>
{
    Console.WriteLine("[Program] Creating BlobServiceClient...");
    return new BlobServiceClient(azureStorageConnectionString);
});

// Register Share Client
builder.Services.AddSingleton(x =>
{
    Console.WriteLine("[Program] Creating ShareClient...");
    return new ShareClient(azureStorageConnectionString, fileShareName);
});

// Register Blob Container Name for injection into HomeController
builder.Services.AddSingleton(configuration.GetSection("AzureStorage:BlobContainerName"));

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Default route
app.MapControllerRoute(
  name: "default",
  pattern: "{controller=Home}/{action=Admin}/{id?}");

app.MapRazorPages();

Console.WriteLine("[Program] Application starting...");
app.Run();