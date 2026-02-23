//using MyTailor.Core.RepositoryInterfaces;
//using MyTailor.Core.SharedKernel;
//using MyTailor.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StructureMap;
using Swashbuckle.AspNetCore.Swagger;
using System;
using MyTailor.Core.AppSettings;
using MyTailor.Infrastructure;
using MyTailor.Web.Mapper;
using MyTailor.Infrastructure.Extensions;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using MyTailor.Web.Identity;
using Microsoft.AspNetCore.Identity;
using AspNet.Security.OpenIdConnect.Primitives;
using OpenIddict.Abstractions;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.FileProviders;
using System.IO;
using MyTailor.Web.Helpers;
//using MyTailor.Infrastructure.Extensions;
//using NLog;
//using NLog.Extensions;
//using NLog.Targets;
//using NLog.Extensions.Logging;
//using NLog.Web;
using Microsoft.AspNetCore.Mvc.Versioning;
using MyTailor.Web.Filters;

namespace MyTailor.Web
{
    public class Startup
    {
        public Startup(IConfiguration config)
        {
            Configuration = config;
        }

        public static IConfiguration Configuration { get; set; }

        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();
            Configuration = builder.Build();
           
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            //API  version

            services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.ApiVersionReader = new HeaderApiVersionReader("api-version");
            });


            // TODO: Add DbContext and IOC
            // string dbName = Guid.NewGuid().ToString();

            //services.AddDbContext<AppDbContext>(options =>
            //    options.UseInMemoryDatabase(dbName));
            //options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            /*connection  */
            var appSettings = Configuration.GetSection("AppSettings");
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.AddScoped<IAppSettings, AppSettings>();
            //services.AddSingleton(c => new ConnectionString(Configuration["AppSettings:DataBaseSettings:ConnectionString"]));
            services.AddSingleton(c => new SqlConnectionFactory(Configuration["AppSettings:DataBaseSettings:ConnectionString"]));
            services.AddScoped<IAccountManager, AccountManager>();
            services.AddTransient<IEmailSender, MessageSenderServices>();
            services.AddScoped<ApiExceptionFilter>();
            //services and repository
            services.AddMyTailorServiceExtension();

            //Identity 
            services.AddDbContext<MyTailorIdentityContext>(options =>
            {
                // Configure the context to use Microsoft SQL Server.
                options.UseSqlServer(Configuration["AppSettings:DataBaseSettings:ConnectionString"]);
                // Register the entity sets needed by OpenIddict.
                // Note: use the generic overload if you need
                // to replace the default OpenIddict entities.
                options.UseOpenIddict();
            });

           
            // Register the Identity services.
            services.AddIdentity<MyTailorIdentityUser, MyTailorIdentityRole>(options => {

               
                // User settings
                options.User.RequireUniqueEmail = true;
               
                //// Password settings

                options.Password.RequiredLength = 4;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
              
                //    //// Lockout settings
                //    //options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
                //    //options.Lockout.MaxFailedAccessAttempts = 10;







            })
                .AddEntityFrameworkStores<MyTailorIdentityContext>()
                .AddDefaultTokenProviders();

            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
            JwtSecurityTokenHandler.DefaultOutboundClaimTypeMap.Clear();

            var secret = Configuration["AppSettings:JWTSettings:Secret"];
            var audience = Configuration["AppSettings:JWTSettings:Audience"];
            var issuer = Configuration["AppSettings:JWTSettings:Issuer"];
            int tokenExpiresSpan;
            int refreshExpiresSpan;
            int.TryParse(Configuration["AppSettings:JWTSettings:TokenExpiresSpan"], out tokenExpiresSpan);           
            int.TryParse(Configuration["AppSettings:JWTSettings:RefreshExpiresSpan"], out refreshExpiresSpan);
            //var audienceConfig = Configuration2.GetSection("AppSettings:JWTSettings");

            // Configure Identity to use the same JWT claims as OpenIddict instead
            // of the legacy WS-Federation claims it uses by default (ClaimTypes),
            // which saves you from doing the mapping in your authorization controller.
            // Configure Identity to use the same JWT claims as OpenIddict instead
            // of the legacy WS-Federation claims it uses by default (ClaimTypes),
            // which saves you from doing the mapping in your authorization controller.
            services.Configure<IdentityOptions>(options =>
            {
                options.ClaimsIdentity.UserNameClaimType = OpenIdConnectConstants.Claims.Name;
                options.ClaimsIdentity.UserIdClaimType = OpenIdConnectConstants.Claims.Subject;
                options.ClaimsIdentity.RoleClaimType = OpenIdConnectConstants.Claims.Role;
            });

            var keyByteArray = Encoding.UTF8.GetBytes(secret);
            var signKey = new SymmetricSecurityKey(keyByteArray);

            services.AddAuthentication(options =>
            {
                // This will override default cookies authentication scheme
                //options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                
            })
             .AddJwtBearer(options =>
             {
                 options.Authority = audience;
                 options.Audience = audience;
                 options.RequireHttpsMetadata = false;
                 options.SaveToken = true;
                 //options.Events = new JwtBearerEvents
                 //{

                 //}
                 options.TokenValidationParameters = new TokenValidationParameters
                 {

                     NameClaimType = OpenIdConnectConstants.Claims.Subject,
                     RoleClaimType = OpenIdConnectConstants.Claims.Role,
                     ValidIssuer = issuer,
                     ValidAudience = audience,
                     IssuerSigningKey = signKey, //new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                     
                 };
                 options.Configuration = new OpenIdConnectConfiguration();
                 options.Events = new JwtBearerEvents
                 {
                     OnAuthenticationFailed = context =>
                     {
                         if (context.Request.Path.Value.StartsWith("/api"))
                         {
                             context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                         }
                         return Task.CompletedTask;
                     }
                 };
             });

            services.AddAuthentication()
               // https://console.developers.google.com/projectselector/apis/library?pli=1
               .AddGoogle(options =>
               {
                   options.ClientId = Configuration["Authentication:Google:ClientId"];
                   options.ClientSecret =Configuration["Authentication:Google:ClientSecret"];
               })
               // https://developers.facebook.com/apps
               .AddFacebook(options =>
               {
                   options.AppId = Configuration["Authentication:Facebook:AppId"];
                   options.AppSecret = Configuration["Authentication:Facebook:AppSecret"];
               })
               // https://apps.twitter.com/
               .AddTwitter(options =>
               {
                   options.ConsumerKey = Configuration["Authentication:Twitter:ConsumerKey"];
                   options.ConsumerSecret = Configuration["Authentication:Twitter:ConsumerSecret"];
               })
               // https://apps.dev.microsoft.com/?mkt=en-us#/appList
               .AddMicrosoftAccount(options =>
               {
                   options.ClientId = Configuration["Authentication:Microsoft:ClientId"];
                   options.ClientSecret = Configuration["Authentication:Microsoft:ClientSecret"];
               });


            services.AddOpenIddict()

                // Register the OpenIddict core services.
                .AddCore(options =>
                {
                    
                    // Configure OpenIddict to use the Entity Framework Core stores and models.
                    options.UseEntityFrameworkCore()
                           .UseDbContext<MyTailorIdentityContext>();
                })

                // Register the OpenIddict server handler.
                .AddServer(options =>
                {
                   
                    // Register the ASP.NET Core MVC services used by OpenIddict.
                    // Note: if you don't call this method, you won't be able to
                    // bind OpenIdConnectRequest or OpenIdConnectResponse parameters.
                    options.UseMvc();
                    // Enable the authorization, logout, token and userinfo endpoints.
                    options.EnableAuthorizationEndpoint("/connect/authorize")
                           .EnableLogoutEndpoint("/connect/logout")
                           .EnableTokenEndpoint("/connect/token")
                           .EnableUserinfoEndpoint("/api/userinfo");

                    // Note: the Mvc.Client sample only uses the code flow and the password flow, but you
                    // can enable the other flows if you need to support implicit or client credentials.
                    options.AllowAuthorizationCodeFlow()
                           .AllowPasswordFlow()
                           .AllowRefreshTokenFlow();
                          /* .AllowImplicitFlow();*/// To enable external logins to authenticate

                    options.SetAccessTokenLifetime(TimeSpan.FromMinutes(tokenExpiresSpan));
                    options.SetIdentityTokenLifetime(TimeSpan.FromMinutes(tokenExpiresSpan));
                    options.SetRefreshTokenLifetime(TimeSpan.FromMinutes(refreshExpiresSpan));
                    //issues new refresh tokens every time then enable this options
                    options.UseRollingTokens();
                    // During development, you can disable the HTTPS requirement.
                    options.DisableHttpsRequirement();

                    // Mark the "email", "profile" and "roles" scopes as supported scopes.
                    options.RegisterScopes(OpenIdConnectConstants.Scopes.Email,
                                           OpenIdConnectConstants.Scopes.Profile,
                                           OpenIddictConstants.Scopes.Roles);

                    // When request caching is enabled, authorization and logout requests
                    // are stored in the distributed cache by OpenIddict and the user agent
                    // is redirected to the same page with a single parameter (request_id).
                    // This allows flowing large OpenID Connect requests even when using
                    // an external authentication provider like Google, Facebook or Twitter.
                    options.EnableRequestCaching();

                    // During development, you can disable the HTTPS requirement.
                    options.DisableHttpsRequirement();


                  
                    // Note: to use JWT access tokens instead of the default
                    // encrypted format, the following lines are required:
                    //
                    options.UseJsonWebTokens();
                    options.AddSigningKey(signKey);
                    options.AddEphemeralSigningKey();

                    // Note: if you don't want to specify a client_id when sending
                    // a token or revocation request, uncomment the following line:
                    //
                    // options.AcceptAnonymousClients();

                    // Note: if you want to process authorization and token requests
                    // that specify non-registered scopes, uncomment the following line:
                    //
                    // options.DisableScopeValidation();

                    // Note: if you don't want to use permissions, you can disable
                    // permission enforcement by uncommenting the following lines:
                    //
                    // options.IgnoreEndpointPermissions()
                    //        .IgnoreGrantTypePermissions()
                    //        .IgnoreScopePermissions();
                })

                // Register the OpenIddict validation handler.
                // Note: the OpenIddict validation handler is only compatible with the
                // default token format or with reference tokens and cannot be used with
                // JWT tokens. For JWT tokens, use the Microsoft JWT bearer handler.
                .AddValidation();
            //end Identity 

            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MapperProfile());
            });
            var mapper = config.CreateMapper();
            services.AddSingleton(mapper);

            services.AddMyTailorRepositoryExtension();


            services.AddMvc().AddJsonOptions(options =>
            {
                options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });

            //services.AddMvc()
            //    .AddControllersAsServices()
            //    .SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new Info { Title = "My API", Version = "v1" });
            //});

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info
                {
                    Title = "My API",
                    Version = "v1",
                    Description = "A simple example ASP.NET Core Web API",
                    Contact = new Contact { Name = "Nadeem", Email = "", Url = "MyTailor" }
                });
            });

            /*
            var container = new Container();

            container.Configure(config =>
            {
                config.Scan(_ =>
                {
                    _.AssemblyContainingType(typeof(Startup)); // Web
                    _.AssemblyContainingType(typeof(BaseEntity)); // Core
                    _.Assembly("MyTailor.Infrastructure"); // Infrastructure
                    _.WithDefaultConventions();
                    _.ConnectImplementationsToTypesClosing(typeof(IHandle<>));
                });

                // TODO: Add Registry Classes to eliminate reference to Infrastructure

                // TODO: Move to Infrastucture Registry
                config.For(typeof(IRepository<>)).Add(typeof(EfRepository<>));

                //Populate the container using the service collection
                config.Populate(services);
            });

            return container.GetInstance<IServiceProvider>();
            */

        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
           //var t =  Configuration["AppSettings:DataBaseSettings:ConnectionString"];

            //GlobalDiagnosticsContext.Set("connectionString", Configuration["AppSettings:DataBaseSettings:ConnectionString"]);
            //env.ConfigureNLog("nlog.config");
            //loggerFactory.AddNLog();
            
           
            loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            loggerFactory.AddDebug();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            //app.UseHttpsRedirection();
            #region static files
            app.UseStaticFiles();
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "Uploads")),
                RequestPath = "/content"
            });

            #endregion
            app.UseCookiePolicy();

            //node_modules not available in production
            //if (env.IsDevelopment())
            //{
            //    app.UseStaticFiles(new StaticFileOptions
            //    {
            //        FileProvider = new PhysicalFileProvider(Path.Combine(env.ContentRootPath, "node_modules")),
            //        RequestPath = "/node_modules"
            //    });
            //}
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();
            //url http://localhost:57678/swagger/
            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            app.UseAuthentication();
            
            // Serialize all exceptions to JSON
            var jsonExceptionMiddleware = new JsonExceptionMiddleware(
                app.ApplicationServices.GetRequiredService<IHostingEnvironment>());
            app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandler = jsonExceptionMiddleware.Invoke });


            app.UseMvc(routes =>
            {
                //routes.MapRoute(
                //  name: "default_route",
                //  template: "{controller}/{action}/{id?}");
                routes.MapRoute("default_route", "{controller}/{action}/{id?}");

                routes.MapRoute("default", "{controller=Home}/{action=Index}/{id?}");

                //routes.MapRoute(
                //    name: "default",
                //    template: "{controller=Home}/{action=About}/{id?}");





                // when the user types in a link handled by client side routing to the address bar 
                // or refreshes the page, that triggers the server routing. The server should pass 
                // that onto the client, so Angular can handle the route

                routes.MapSpaFallbackRoute("spa-fallback", new { controller = "Home", action = "Index" });
                // Catch all Route - catches anything not caught be other routes
                routes.MapRoute(
                    name: "catch-all",
                    template: "{*url}",
                    defaults: new { controller = "Home", action = "Index" });
            });


            //app.UseMvc(routes =>
            //{
            //    routes.MapRoute(
            //        name: "default",
            //        template: "{controller=Home}/{action=Index}/{id?}");
            //});
        }
    }
}
