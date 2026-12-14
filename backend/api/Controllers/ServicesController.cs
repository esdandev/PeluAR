using Microsoft.AspNetCore.Mvc;
using PeluAR.Application.Services;

namespace PeluAR.Api.Controllers;

[ApiController]
[Route("api/services")]
public sealed class ServicesController(IServiceCatalogService serviceCatalog, IWebHostEnvironment env) : ControllerBase
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly HashSet<string> AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ServiceResponse>>> List(CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.ListAsync(cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponse>> Create(CreateServiceRequest request, CancellationToken cancellationToken)
    {
        var response = await serviceCatalog.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ServiceResponse>> Update(Guid id, UpdateServiceRequest request, CancellationToken cancellationToken)
    {
        return Ok(await serviceCatalog.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/photo")]
    public async Task<ActionResult<ServiceResponse>> UploadPhoto(Guid id, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
            return Problem(detail: "El archivo es obligatorio.", statusCode: StatusCodes.Status400BadRequest);
        if (file.Length > MaxPhotoBytes)
            return Problem(detail: "La imagen no puede superar los 5 MB.", statusCode: StatusCodes.Status400BadRequest);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext) || !AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            return Problem(detail: "Formato de imagen inválido. Usá JPG, PNG o WebP.", statusCode: StatusCodes.Status400BadRequest);

        var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
        var folder = Path.Combine(webRoot, "uploads", "services");
        Directory.CreateDirectory(folder);

        var fileName = $"{id}{ext}";
        var filePath = Path.Combine(folder, fileName);
        await using (var stream = new FileStream(filePath, FileMode.Create))
            await file.CopyToAsync(stream, cancellationToken);

        return Ok(await serviceCatalog.UpdatePhotoAsync(id, $"/uploads/services/{fileName}", cancellationToken));
    }
}
