using Application.Common;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Enums;

namespace Application.Features.Personal.Queries
{
    public class GetPersonalPagedHandler : IRequestHandler<GetPersonalPaged, PagedResult<Domain.Entities.Personal>>
    {
        // TODO: Inyectar el repositorio de Personal
        private readonly IList<Domain.Entities.Personal> _demoPersonal = new List<Domain.Entities.Personal>
        {
            new Domain.Entities.Personal { Id = 1, Nombre = "Pedro", Apellido = "Mecánico", Rol = Rol.Mecanico },
            new Domain.Entities.Personal { Id = 2, Nombre = "Ana", Apellido = "Recepcionista", Rol = Rol.Recepcionista },
            new Domain.Entities.Personal { Id = 3, Nombre = "Juan", Apellido = "Administrador", Rol = Rol.Admin }
        };

    public async Task<PagedResult<Domain.Entities.Personal>> Handle(GetPersonalPaged request, CancellationToken cancellationToken)
        {
            // Simulación de paginación y filtro
            var query = _demoPersonal.AsQueryable();
            if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(p => p.Nombre.Contains(request.Search) || p.Apellido.Contains(request.Search));
            if (request.Rol.HasValue)
                query = query.Where(p => p.Rol == request.Rol.Value);
            var total = query.Count();
            var items = query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToList();
            return new PagedResult<Domain.Entities.Personal>
            {
                Items = items,
                TotalCount = total,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
