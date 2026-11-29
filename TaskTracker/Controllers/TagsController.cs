using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TaskTracker.DTOs;
using TaskTracker.Services;

namespace TaskTracker.Controllers
{
    [ApiController]
    [Route("api/tags")]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;
        private readonly IValidator<CreateTagRequest> _createValidator;
        private readonly IValidator<UpdateTagRequest> _updateValidator;

        public TagsController(
            ITagService tagService,
            IValidator<CreateTagRequest> createValidator,
            IValidator<UpdateTagRequest> updateValidator)
        {
            _tagService = tagService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        public async Task<ActionResult<List<TagResponse>>> GetAll()
            => Ok(await _tagService.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TagResponse>> GetById([FromRoute] int id)
        {
            var tag = await _tagService.GetByIdAsync(id);
            if (tag == null) return NotFound();
            return Ok(tag);
        }

        [HttpPost]
        public async Task<ActionResult<TagResponse>> Create([FromBody] CreateTagRequest request)
        {
            var validation = await _createValidator.ValidateAsync(request);
            if (!validation.IsValid) return ValidationFailed(validation);

            var created = await _tagService.CreateAsync(request);
            if (created == null) return NameTaken();
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTagRequest request)
        {
            var validation = await _updateValidator.ValidateAsync(request);
            if (!validation.IsValid) return ValidationFailed(validation);

            return await _tagService.UpdateAsync(id, request) switch
            {
                TagOperationResult.NotFound => NotFound(),
                TagOperationResult.NameTaken => NameTaken(),
                _ => NoContent(),
            };
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            bool result = await _tagService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }

        // Тот же формат 400, что у фильтра и [ApiController]
        private ActionResult ValidationFailed(ValidationResult validation)
        {
            foreach (var error in validation.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            var apiBehaviorOptions = HttpContext.RequestServices
                .GetRequiredService<IOptions<ApiBehaviorOptions>>().Value;
            return (ActionResult)apiBehaviorOptions.InvalidModelStateResponseFactory(ControllerContext);
        }

        private ObjectResult NameTaken()
            => Problem(title: "Тег с таким именем уже существует", statusCode: StatusCodes.Status409Conflict);
    }
}
