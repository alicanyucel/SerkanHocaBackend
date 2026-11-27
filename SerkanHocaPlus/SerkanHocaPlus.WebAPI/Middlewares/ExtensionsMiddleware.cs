using Microsoft.AspNetCore.Identity;
using SerkanHocaPlus.Domain.Entities;

namespace SerkanHocaPlus.WebAPI.Middlewares
{
    public static class ExtensionsMiddleware
    {
        public static void CreateFirstUser(WebApplication app)
        {
            using (var scoped = app.Services.CreateScope())
            {
                var userManager = scoped.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

                if (!userManager.Users.Any(p => p.UserName == "admin"))
                {
                    AppUser user = new()
                    {
                        UserName = "admin",
                        Email = "admin@admin.com",
                        FirstName = "Serkan",
                        LastName = "Hoca",
                        EmailConfirmed = true
                    };

                    userManager.CreateAsync(user, "alicanyucelserkanhoca+123.").Wait();
                }
            }
        }
    }
}
