namespace OnlineShopWebApp.Interface
{
    public interface IBasketService
    {
        string GetOrCreateBasketId();
        void MergeGuestBasketToUserBasket(string userId);
        void MergeGuestFavoriteToUserFavorite(string userId);
    }
}
