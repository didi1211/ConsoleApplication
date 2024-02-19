using project;
using project.Data;

var dbContext = new ApplicationDbContext();

var app = new Application(dbContext);
app.Run();
