using CQRS.Core.Exceptions;
using CQRS.Core.Infrastracture;
using Microsoft.AspNetCore.Mvc;
using Post.Cmd.Api.Commands;
using Post.Common.DTOs;

namespace Post.Cmd.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EditCommentController: ControllerBase
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly ILogger<EditCommentController> _logger;
        
        public EditCommentController(ICommandDispatcher commandDispatcher, ILogger<EditCommentController> logger)
        {
            _commandDispatcher = commandDispatcher;
            _logger = logger;
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> EditCommentAsync(Guid id, EditCommentCommand commentCommand)
        {
            try
            {
                commentCommand.Id = id;
                await _commandDispatcher.SendAsync(commentCommand);
                return Ok(new BaseResponse
                {
                    Message = "Edit comment request completed successfully"
                });
        
           }
           catch (InvalidOperationException ex)
            {
                _logger.Log(LogLevel.Warning, ex, "Client made a bad request!");
                return BadRequest(new BaseResponse
                {
                    Message = ex.Message
                });
            }
            catch (AggregateNotFoundException ex)
            {
                _logger.Log(LogLevel.Warning, ex, "Could not retrieve aggregate, client passed an invalid message ID!");
                return BadRequest(new BaseResponse
                {
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                const string SAFE_ERROR_MESSAGE = "Error while processing request to edit a comment!";
                _logger.Log(LogLevel.Error, ex, SAFE_ERROR_MESSAGE);
                return StatusCode(StatusCodes.Status500InternalServerError, new BaseResponse
                {
                    Message = SAFE_ERROR_MESSAGE,
                });
            }
        }
        
    }
}