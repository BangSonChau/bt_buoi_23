//câu lệnh tạo project Blazor: dotnet new webapi -n dotnet08_blazor_web
//câu lệnh chạy project Blazor: dotnet watch

//-----------------------------------------------------
var builder = WebApplication.CreateBuilder(args);

//thêm thư viện server cho blazor server
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();


var app = builder.Build();

app.UseRouting();

//sử dụng thư mục wwwroot để chứa nội dung hình ảnh css cho website
app.UseStaticFiles();

//chọn ra trang mặc định của web
app.MapFallbackToPage("/_Host");

//hub client để cập nhật giao diện
app.MapBlazorHub();

app.Run();


