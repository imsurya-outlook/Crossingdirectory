namespace AdvertisingPortal.Application.Interfaces;

/// <summary>
/// Pictures of the WhatsApp shops directory (public.shops.picture), shown for advertisements linked to a shop
/// ("ShopId") that have no uploaded images of their own.
/// </summary>
public interface IShopImageService
{
    /// <summary>Picture URLs of the given shops that have a picture, by shop id. Shops without one are left out.</summary>
    Task<IReadOnlyDictionary<int, string>> GetPictureUrlsAsync(IEnumerable<int> shopIds, CancellationToken ct = default);

    /// <summary>The stored picture, or null when the shop has none.</summary>
    Task<ShopPicture?> GetPictureAsync(int shopId, CancellationToken ct = default);

    /// <summary>
    /// URLs of the shop's extra photos (public.shop_photos, the "More photos" of the WhatsApp admin portal),
    /// oldest first. Empty when the shop has none or the table does not exist.
    /// </summary>
    Task<IReadOnlyList<string>> GetExtraPhotoUrlsAsync(int shopId, CancellationToken ct = default);

    /// <summary>One extra photo of the shop, or null when the shop has no photo with that id.</summary>
    Task<ShopPicture?> GetExtraPhotoAsync(int shopId, long photoId, CancellationToken ct = default);
}

public sealed record ShopPicture(byte[] Data, string ContentType);
