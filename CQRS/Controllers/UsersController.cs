namespace CQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<ActionResult<List<UserModel>>> GetAll()
        {
           ReadUserQuery readUserQuery = new ReadUserQuery();
            return await _mediator.Send(readUserQuery);
            // return await Task.FromResult(_mediator.Send(readUserQuery).Result);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserModel>> GetById(int id)
        {
            ReadUserByIDQuery readUserByIDQuery = new ReadUserByIDQuery(id);
            return await _mediator.Send(readUserByIDQuery);
        }
        [HttpPut]
        public async Task<ActionResult<UserModel>> Update(UserModel userModel)
        {
            UpdateUserCommand updateUserCommand = new UpdateUserCommand(userModel);
            return await _mediator.Send(updateUserCommand);
        }
        [HttpPost]
        public async Task<ActionResult<UserModel>> Add(UserModel userModel)
        {
            AddUSerCommand addUSerCommand = new AddUSerCommand(userModel.id,userModel.name,userModel.email);
            return await _mediator.Send(addUSerCommand);
        }

    }
}
