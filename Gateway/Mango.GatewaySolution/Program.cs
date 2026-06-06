using Mango.GatewaySolution.Extensions;
using Ocelot.DependencyInjection;
  using Ocelot.Middleware;

  var builder = WebApplication.CreateBuilder(args);
  builder.AddAppAuthentication();

// Ocelot Basic setup
//   builder.Configuration
//       .SetBasePath(builder.Environment.ContentRootPath)
//       .AddOcelot(); // single ocelot.json file in read-only mode

// Setup for production and development
if (builder.Environment.EnvironmentName.ToString()!.ToLower().Equals("production"))
{
    builder.Configuration.AddJsonFile("ocelot.Production.json", optional: false, reloadOnChange: true);
}
else
{
    builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
}

  
  //builder.Configuration.AddJsonFile("ocelot.json",optional:false, reloadOnChange: true);
  builder.Services.AddOcelot(builder.Configuration);

  // Add your features
  if (builder.Environment.IsDevelopment())
  {
      builder.Logging.AddConsole();
  }

  // Add middlewares aka app.Use*()
  var app = builder.Build();
  await app.UseOcelot();
  await app.RunAsync();

// using Mango.GatewaySolution.Extensions;
// using Ocelot.DependencyInjection;
// using Ocelot.Middleware;


// var builder = WebApplication.CreateBuilder(args);
// builder.AddAppAuthentication();
// builder.Services.AddOcelot();

// var app = builder.Build();


// app.MapGet("/", () => "Hello World!");
// await app.UseOcelot();
// await app.RunAsync();

