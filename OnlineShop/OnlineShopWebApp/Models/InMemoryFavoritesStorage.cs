namespace OnlineShopWebApp.Models
{
    public class InMemoryFavoritesStorage
    {
        private static List<FavoriteItem> _favoriteItems = [];
        public void Add (FavoriteItem favoriteItem)
        {
            _favoriteItems.Add (favoriteItem);
        }


    }
}
