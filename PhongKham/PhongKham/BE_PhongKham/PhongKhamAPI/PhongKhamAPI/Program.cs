//using Microsoft.EntityFrameworkCore;
//using PhongKhamAPI.Data;

//namespace PhongKhamAPI
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.
//            builder.Services.AddControllers();
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();

//            //// 🔹 Thêm dòng này để đăng ký DbContext:
//            builder.Services.AddDbContext<DA_QL_PHONGKHAM_FULLContext>(options =>
//                options.UseSqlServer(builder.Configuration.GetConnectionString("PhongKhamDB")));

//            var app = builder.Build();

//            // Configure the HTTP request pipeline.
//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI();
//            }

//            app.UseHttpsRedirection();

//            app.UseAuthorization();

//            app.MapControllers();

//            app.Run();
//        }
//    }
//}
using Microsoft.EntityFrameworkCore;
using PhongKhamAPI.Data;

namespace PhongKhamAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ✅ 1. Cấu hình dịch vụ CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
            });

            // ✅ 2. Thêm các dịch vụ cần thiết
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ✅ 3. Đăng ký DbContext với SQL Server
            builder.Services.AddDbContext<DA_QL_PHONGKHAM_FULLContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("PhongKhamDB")));

            var app = builder.Build();

            // ✅ 4. Kích hoạt middleware CORS
            app.UseCors("AllowAll");

            // ✅ 5. Swagger cho môi trường dev
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // ✅ 6. Các middleware khác
            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
