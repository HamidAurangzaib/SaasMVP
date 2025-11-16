using Microsoft.EntityFrameworkCore;
using SaasMVP.Data;
using SaasMVP.Models;

namespace SaasMVP.Services;

public interface IAssetService
{
    Task<List<Asset>> GetUserAssetsAsync(int userId, string? searchTerm = null);
    Task<Asset?> GetAssetByIdAsync(int assetId, int userId);
    Task<Asset> CreateAssetAsync(Asset asset);
    Task<bool> UpdateAssetAsync(Asset asset);
    Task<bool> DeleteAssetAsync(int assetId, int userId);
}

public class AssetService : IAssetService
{
    private readonly ApplicationDbContext _context;

    public AssetService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Asset>> GetUserAssetsAsync(int userId, string? searchTerm = null)
    {
        var query = _context.Assets.Where(a => a.UserId == userId);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(a => 
                a.Name.Contains(searchTerm) || 
                (a.Description != null && a.Description.Contains(searchTerm)));
        }

        return await query
            .OrderByDescending(a => a.UpdatedAt)
            .ToListAsync();
    }

    public async Task<Asset?> GetAssetByIdAsync(int assetId, int userId)
    {
        return await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.UserId == userId);
    }

    public async Task<Asset> CreateAssetAsync(Asset asset)
    {
        asset.CreatedAt = DateTime.UtcNow;
        asset.UpdatedAt = DateTime.UtcNow;
        
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();
        
        return asset;
    }

    public async Task<bool> UpdateAssetAsync(Asset asset)
    {
        var existingAsset = await _context.Assets.FindAsync(asset.Id);
        if (existingAsset == null || existingAsset.UserId != asset.UserId)
        {
            return false;
        }

        existingAsset.Name = asset.Name;
        existingAsset.Description = asset.Description;
        existingAsset.ThumbnailUrl = asset.ThumbnailUrl;
        existingAsset.AssetData = asset.AssetData;
        existingAsset.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAssetAsync(int assetId, int userId)
    {
        var asset = await _context.Assets
            .FirstOrDefaultAsync(a => a.Id == assetId && a.UserId == userId);
        
        if (asset == null)
        {
            return false;
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        return true;
    }
}

