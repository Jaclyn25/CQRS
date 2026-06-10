using MediatR;

namespace CQRS.Queries
{
    // we sebsecribe to the MediatR library by implementing the IRequest interface, and we specify the return type of the query as List<UserModel>
    public class ReadUserQuery:IRequest<List<UserModel>>
    {

    }
}
