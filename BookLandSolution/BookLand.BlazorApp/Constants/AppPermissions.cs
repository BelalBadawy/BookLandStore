namespace BookLand.BlazorApp.Constants;

/// <summary>
/// Application permission constants for authorization.
/// Matches the backend structure for consistency.
/// </summary>
public static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class Identity
    {
        public static class Users
        {
            public const string Read = "Permission.Identity.Users.Read";
            public const string Create = "Permission.Identity.Users.Create";
            public const string Update = "Permission.Identity.Users.Update";
            public const string Delete = "Permission.Identity.Users.Delete";
        }

        public static class Roles
        {
            public const string Read = "Permission.Identity.Roles.Read";
            public const string Create = "Permission.Identity.Roles.Create";
            public const string Update = "Permission.Identity.Roles.Update";
            public const string Delete = "Permission.Identity.Roles.Delete";
        }
    }

    public static class Product
    {
        public static class Categories
        {
            public const string Read = "Permission.Product.Categories.Read";
            public const string Create = "Permission.Product.Categories.Create";
            public const string Update = "Permission.Product.Categories.Update";
            public const string Delete = "Permission.Product.Categories.Delete";
        }
    }

    public static class Website
    {
        public static class Banners
        {
            public const string Read = "Permission.Website.Banners.Read";
            public const string Create = "Permission.Website.Banners.Create";
            public const string Update = "Permission.Website.Banners.Update";
            public const string Delete = "Permission.Website.Banners.Delete";
        }

        public static class Menus
        {
            public const string Read = "Permission.Website.Menus.Read";
            public const string Create = "Permission.Website.Menus.Create";
            public const string Update = "Permission.Website.Menus.Update";
            public const string Delete = "Permission.Website.Menus.Delete";
        }
    }
}
