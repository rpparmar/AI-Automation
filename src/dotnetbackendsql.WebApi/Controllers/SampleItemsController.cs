namespace dotnetbackendsql.WebApi.Controllers;

/// <summary>
/// Exposes HTTP endpoints for querying and creating sample items.
/// </summary>
[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class SampleItemsController : ControllerBase
{
    private readonly ISampleItemService _sampleItemService;

    /// <summary>
    /// Initializes a new instance of <see cref="SampleItemsController"/>.
    /// </summary>
    /// <param name="sampleItemService">The application service handling sample item use cases.</param>
    public SampleItemsController(ISampleItemService sampleItemService)
    {
        _sampleItemService = sampleItemService ?? throw new ArgumentNullException(nameof(sampleItemService));
    }

    #region Public API Endpoints

    /// <summary>
    /// Retrieves all sample items.
    /// </summary>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>A read-only list of sample items.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SampleItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<SampleItemResponse>>> GetAllAsync(CancellationToken ct)
    {
        var items = await _sampleItemService.GetAllAsync(ct);
        return Ok(items);
    }

    /// <summary>
    /// Retrieves a single sample item by its unique identifier.
    /// </summary>
    /// <param name="id">The unique sample item identifier.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The matching sample item response.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SampleItemResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SampleItemResponse>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var item = await _sampleItemService.GetByIdAsync(id, ct);
        return Ok(item);
    }

    /// <summary>
    /// Creates a new sample item.
    /// </summary>
    /// <param name="request">The sample item creation payload.</param>
    /// <param name="ct">A token to monitor for cancellation requests.</param>
    /// <returns>The created sample item with a Location header pointing to its resource URI.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SampleItemResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SampleItemResponse>> CreateAsync(
        [FromBody] CreateSampleItemRequest request,
        CancellationToken ct)
    {
        var created = await _sampleItemService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = created.Id }, created);
    }

    #endregion
}
