using Company.Template.Application.Interfaces;
using Company.Template.Application.DTOs;
using Microsoft.AspNetCore.Authorization;


public static class StorageEndpoints
{
    public static void MapStorageEndpoints(this WebApplication app)
    {
        app.MapPost("/storage/upload", [Authorize] async (
        IStorageService storage,
        IFormFile file,
        string? folder) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("File is empty");

            using var stream = file.OpenReadStream();

            var path = await storage.UploadAsync(
                stream,
                file.FileName,
                file.ContentType,
                folder);

            return Results.Ok(new UploadResponse { Path = path });
        });

        app.MapGet("/storage/download", [Authorize] async (
        IStorageService storage,
        string path) =>
        {
            var stream = await storage.GetAsync(path);
            return Results.File(stream, "application/octet-stream");
        });

        app.MapDelete("/storage/delete", [Authorize] async (
        IStorageService storage,
        string path) =>
        {
            await storage.DeleteAsync(path);
            return Results.Ok("Deleted");
        });
    }
}