using System.Text;
using Mango.Services.RewardAPI.Data;
using Mango.Services.RewardAPI.Message;
using Mango.Services.RewardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Mango.Services.RewardAPI.Services;

public class RewardService(DbContextOptions<AppDbContext> dbOptions) : IRewardService
{
    private readonly DbContextOptions<AppDbContext> _dbOptions = dbOptions;

    
    public async Task UpdateRewards(RewardsMessage rewardsMessage)
    {
        try
        {
            Rewards rewards = new()
            {
                OrderId = rewardsMessage.OrderId,
                RewardsActivity = rewardsMessage.RewardActivity,
                UserId = rewardsMessage.UserId,
                RewardsDate =  DateTime.Now
            };
            
            await using var _db = new AppDbContext(_dbOptions);
            await _db.Reward.AddAsync(rewards);
            await _db.SaveChangesAsync();
        

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

  }
