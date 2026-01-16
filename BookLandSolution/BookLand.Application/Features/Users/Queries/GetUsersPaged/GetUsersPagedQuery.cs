using BookLand.Application.Dtos.Pagination;
using BookLand.Application.Features.Users.Models.Responses;

namespace BookLand.Application.Features.Users.Queries
{
    public class GetUsersPagedQuery : IRequest<IResponseWrapper<PagedResult<UserResponse>>>, IValidateMe
    {
        public PagedFilterRequest PagedFilterRequest { get; set; }
    }

    public class GetUsersPagedQueryHandler : IRequestHandler<GetUsersPagedQuery, IResponseWrapper<PagedResult<UserResponse>>>
    {
        private readonly IUserService _userService;
        public GetUsersPagedQueryHandler(IUserService userService)
        {
            _userService = userService;
        }
        public async ValueTask<IResponseWrapper<PagedResult<UserResponse>>> Handle(GetUsersPagedQuery request, CancellationToken cancellationToken)
        {
            return await _userService.GetUsersPagedQueryAsync(request.PagedFilterRequest, cancellationToken);
        }
    }
}
