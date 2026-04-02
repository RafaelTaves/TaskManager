using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.DeleteTask;
using TaskManager.Application.UseCases.GetAllTasks;
using TaskManager.Application.UseCases.GetTaskById;
using TaskManager.Application.UseCases.RegisterTask;
using TaskManager.Application.UseCases.UpdateTask;
using TaskManager.Communication.Requests.Tasks;
using TaskManager.Communication.Responses.Shared;
using TaskManager.Communication.Responses.Tasks;

namespace TaskManager.API.Controllers;

[Route("api/tasks")]
[ApiController]
public class TaskController(
    RegisterTaskUseCase registerTaskUseCase,
    UpdateTaskUseCase updateTaskUseCase,
    GetAllTasksUseCase getAllTasksUseCase,
    GetTaskByIdUseCase getTaskByIdUseCase,
    DeleteTaskUseCase deleteTaskUseCase) : ControllerBase
{
    private readonly RegisterTaskUseCase _registerUseCase = registerTaskUseCase;
    private readonly UpdateTaskUseCase _updateTaskUseCase = updateTaskUseCase;
    private readonly GetAllTasksUseCase _getAllTasksUseCase = getAllTasksUseCase;
    private readonly GetTaskByIdUseCase _getTaskByIdUseCase = getTaskByIdUseCase;
    private readonly DeleteTaskUseCase _deleteTaskUseCase = deleteTaskUseCase;

    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisterTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    public IActionResult Register([FromBody] RequestRegisterTaskJson request)
    {
        try
        {
            var response = _registerUseCase.Execute(request);
            return Created(string.Empty, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(CreateErrorResponse(ex.Message));
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ResponseTaskJson>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var response = _getAllTasksUseCase.Execute();
        return Ok(response);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        try
        {
            var response = _getTaskByIdUseCase.Execute(id);
            return Ok(response);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(CreateErrorResponse(ex.Message));
        }
    }

    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseUpdateTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult Update([FromRoute] Guid id, [FromBody] RequestRegisterTaskJson request)
    {
        try
        {
            var response = _updateTaskUseCase.Execute(id, request);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(CreateErrorResponse(ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(CreateErrorResponse(ex.Message));
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromRoute] Guid id)
    {
        try
        {
            _deleteTaskUseCase.Execute(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(CreateErrorResponse(ex.Message));
        }
    }

    private static ResponseErrorsJson CreateErrorResponse(string message)
    {
        return new ResponseErrorsJson
        {
            Errors = [message]
        };
    }
}
