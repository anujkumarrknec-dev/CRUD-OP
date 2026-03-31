using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var blogs = new List<Blog>
{
new Blog { Title = "My First Post", Body= "My first Post"},
new Blog { Title = "My second Post", Body= "My Second Post"}
};

app.MapGet("/", () => "I am root");

app.MapGet("/blogs", () =>
{
    return blogs;
});

app.MapGet("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
    {
    return Results.NotFound();
    }
    else
    {
        return Results.Ok(blogs[id]);
    }
    
});

app.MapPost("/blogs", (Blog blog) => {
   blogs.Add(blog) ;
   return Results.Created($"/blogs/{blogs.Count-1}", blog);
});

app.MapDelete("/blogs/{id}", (int id) =>
{
    if (id < 0 || id >= blogs.Count)
    {
    return Results.NotFound();
    }
    else
    {
        //var blog= blogs[id];
        blogs.RemoveAt(id);
        return Results.NoContent();
    }
    
});

app.Run();

public class Blog
{
    public required string Title {get; set;}
    public required string Body {get; set;}
}