namespace BookLand.Application.Features.Roles.Commands
{
    public class CreateRoleCommand : IRequest<IResponseWrapper>, IValidateMe
    {
        public CreateRoleRequest CreateRole { get; set; }
    }

    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, IResponseWrapper>
    {
        private readonly IRoleService _roleService;

        public CreateRoleCommandHandler(IRoleService roleService)
        {
            _roleService = roleService;
        }

        public async ValueTask<IResponseWrapper> Handle(CreateRoleCommand request, CancellationToken ct)
        {
            return await _roleService.CreateRoleAsync(request.CreateRole);
        }
    }
}
