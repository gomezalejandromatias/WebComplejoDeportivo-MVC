using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using WebComplejoDeportivo_MCV.Data;
using WebComplejoDeportivo_MCV.Models;
using Microsoft.EntityFrameworkCore;

namespace WebComplejoDeportivo_MCV.Autenticacion
{
    public class UsuarioClaimsFactory : UserClaimsPrincipalFactory<Usuario>
    {

        private readonly ComplejoDbContext _context;

        public UsuarioClaimsFactory(
            UserManager<Usuario> userManager,
            IOptions<IdentityOptions> options,
            ComplejoDbContext context)
            : base(userManager, options)
        {
            _context = context;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Usuario usuario)
        {
            var identity = await base.GenerateClaimsAsync(usuario);

            var rol = await _context.Roles
                .FirstOrDefaultAsync(r => r.Id == usuario.RolId);

            if (rol != null && rol.Activo)
            {
                identity.AddClaim(new Claim(
                    identity.RoleClaimType, rol.Nombre));
            }

            return identity;
        }






    }
}
