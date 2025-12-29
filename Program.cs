var builder = WebApplication.CreateBuilder(args);
//build
builder.Services.AddRazorPages(); 
builder.Services.AddServerSideBlazor(); 


builder.Services.AddHttpClient();



var app = builder.Build();
//use: Sử dụng thư viện
app.UseHttpsRedirection(); 


app.MapBlazorHub(); 
app.MapFallbackToPage("/_Host"); 

app.UseStaticFiles();


app.Run(); 

