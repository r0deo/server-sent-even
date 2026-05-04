
using System.Collections.Concurrent;

ConcurrentDictionary<string, jobs>  jobs = new ConcurrentDictionary<string, jobs>();

var builder = WebApplication.CreateBuilder(args);

 
builder.Services.AddOpenApi();

var app = builder.Build();


 

app.MapPost("/jobs",  (jobMetaData jobMetaData) =>
{
    var jobId =  Guid.NewGuid().ToString();
    jobs.TryAdd(jobId, new jobs());
    return Results.Ok(new { jobId, status = "Queued" });

});

app.MapGet("/streams/{jobId}", async(string jobId, HttpContext httpContext) =>
{
     httpContext.Response.Headers["Content-Type"] = "text/event-stream";
     if (!jobs.TryGetValue(jobId, out var job))
    {
        return Results.NotFound(new { jobId, status = "Not Found" });
    }
   while (job.Progress < 100)
{
    await Task.Delay(2000);
    job.Progress += 10;
    await httpContext.Response.WriteAsync($"data: {{\"progress\": {job.Progress}}}\n\n");
    await httpContext.Response.Body.FlushAsync();
}
return Results.Ok();
}
);
app.Run();


 
class jobs
{
    public int Progress { get; set; }
}
class jobMetaData
{
    public string name { get; set; }
    public string type { get; set; }
}

 
