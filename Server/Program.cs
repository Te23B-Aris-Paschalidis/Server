WebApplication app = WebApplication.Create(args);

List<Elev> elever = [
  new() {Name = "Aris" , Subject = "Prg", Wage = 51000} ,
  new() {Name = "Marting" , Subject = "Dig", Wage = 5} ,
  new() {Name = "Karim" , Subject = "Ai", Wage = -3} ,

];


app.MapGet("/", Hello);
app.MapGet("/aris", Aris);
app.MapGet("/elev", GimmeElev);
app.MapGet("/elev/{n}", GimmeOneTeacher);


app.Run();


List<Elev> GimmeElev()
{
    return elever;
}

IResult GimmeOneTeacher(int n)
{

if (n < 0 || n >  elever.Count)
    {
        return Results.NotFound();
    }
    return Results.Ok(elever[n]);
}


static string Hello()
{
    return"Hello TE23B";
}

static string Aris()
{
    return "Världens bästa elev";
}