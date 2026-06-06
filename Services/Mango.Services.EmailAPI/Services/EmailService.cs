using System.Text;
using Mango.Services.EmailAPI.Data;
using Mango.Services.EmailAPI.Message;
using Mango.Services.EmailAPI.Models;
using Mango.Services.EmailAPI.Models.Dto;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.EmailAPI.Services;

public class EmailService(DbContextOptions<AppDbContext> dbOptions) : IEmailService
{
    private DbContextOptions<AppDbContext> _dbOptions = dbOptions;

    public async Task EmailCartAndLog(CartDto cartDto)
    {
        StringBuilder message = new ();
        
        message.AppendLine("<br/>Cart Email Requested ");
        message.AppendLine("<br/>Total "+ cartDto.CartHeader!.CartTotal);
        message.AppendLine("<br/>");
        message.AppendLine("<ul>");
        foreach (var item in cartDto.CartDetails!)
        {
            message.AppendLine("<li>");
            message.AppendLine(item.Product!.Name + " x "+ item.Count);
            message.AppendLine("</li>");   
        }
        message.AppendLine("</ul>");

        await LogAndEmail(message.ToString(), cartDto.CartHeader.Email!);
    }

    public async Task LogOrderPlaced(RewardsMessage rewardsDto)
    {
         string message = "New Order Placed. <br/> Order ID : " + rewardsDto.OrderId;
       await LogAndEmail(message, "rodoldo.depena@gmail.com");
    }

    public async Task RegisterUserEmailAndLog(string email)
    {
       string message = "User Registration Successful. <br/> Email : " + email;
       await LogAndEmail(message, "rodoldo.depena@gmail.com");
    }

    private async Task<bool> LogAndEmail (string message, string email)
    {
        try
        {
            EmailLogger emailLog = new()
            {
                Email = email,
                EmailSent = DateTime.Now,
                Message = message
            };
            
            await using var _db = new AppDbContext(_dbOptions);
            await _db.EmailLogger.AddAsync(emailLog);
            await _db.SaveChangesAsync();

            return true;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return false;
        }
    }
}
