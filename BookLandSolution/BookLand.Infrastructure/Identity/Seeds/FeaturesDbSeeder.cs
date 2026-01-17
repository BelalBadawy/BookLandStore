
using BookLand.Domain.Entities;

namespace BookLand.Infrastructure.Persistence.DbInitializers
{
    public class FeaturesDbSeeder
    {
        private readonly ApplicationDbContext _dbContext;

        public FeaturesDbSeeder(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SeedFeaturesDatabaseAsync()
        {
            await SeedMenusAsync();
        }

        private async Task SeedMenusAsync()
        {

            if (await _dbContext.Menus.AnyAsync())
                return;

            // =============================
            // 1️⃣ TOP LEVEL MENUS
            // =============================

            var home = new Menu { Title = "Home", Type = "Top", Order = 1 };
            var pages = new Menu { Title = "Pages", Type = "Top", Order = 2 };
            var shop = new Menu { Title = "Shop", Type = "Top", Order = 3 };
            var blog = new Menu { Title = "Blog", Type = "Top", Order = 4 };
            var postLayout = new Menu { Title = "Post Layout", Type = "Top", Order = 5 };
            var contact = new Menu { Title = "Contact Us", Link = "contact-us.html", Type = "Top", Order = 6 };

            _dbContext.Menus.AddRange(home, pages, shop, blog, postLayout, contact);
            await _dbContext.SaveChangesAsync(); // IDs GENERATED HERE

            // =============================
            // 2️⃣ HOME CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "Home 1", Link = "index.html", ParentId = home.Id, Type = "Top", Order = 1 },
                new Menu { Title = "Home 2", Link = "index-2.html", ParentId = home.Id, Type = "Top", Order = 2 },
                new Menu { Title = "Home 3", Link = "index-3.html", ParentId = home.Id, Type = "Top", Order = 3 }
            );

            // =============================
            // 3️⃣ PAGES CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "About Us", Link = "about-us.html", ParentId = pages.Id, Type = "Top", Order = 1 },
                new Menu { Title = "My Profile", Link = "my-profile.html", ParentId = pages.Id, Type = "Top", Order = 2 },
                new Menu { Title = "Services", Link = "services.html", ParentId = pages.Id, Type = "Top", Order = 3 },
                new Menu { Title = "FAQ's", Link = "faq.html", ParentId = pages.Id, Type = "Top", Order = 4 },
                new Menu { Title = "Help Desk", Link = "help-desk.html", ParentId = pages.Id, Type = "Top", Order = 5 },
                new Menu { Title = "Coming Soon", Link = "coming-soon.html", ParentId = pages.Id, Type = "Top", Order = 6 },
                new Menu { Title = "Pricing", Link = "pricing.html", ParentId = pages.Id, Type = "Top", Order = 7 },
                new Menu { Title = "Privacy Policy", Link = "privacy-policy.html", ParentId = pages.Id, Type = "Top", Order = 8 },
                new Menu { Title = "Under Construction", Link = "under-construction.html", ParentId = pages.Id, Type = "Top", Order = 9 },
                new Menu { Title = "Error 404", Link = "error-404.html", ParentId = pages.Id, Type = "Top", Order = 10 }
            );

            // =============================
            // 4️⃣ SHOP CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "Shop Grid", Link = "books-grid-view.html", ParentId = shop.Id, Type = "Top", Order = 1 },
                new Menu { Title = "Shop Grid Sidebar", Link = "books-grid-view-sidebar.html", ParentId = shop.Id, Type = "Top", Order = 2 },
                new Menu { Title = "Shop List", Link = "books-list.html", ParentId = shop.Id, Type = "Top", Order = 3 },
                new Menu { Title = "Shop List Sidebar", Link = "books-list-view-sidebar.html", ParentId = shop.Id, Type = "Top", Order = 4 },
                new Menu { Title = "Shop Detail", Link = "books-detail.html", ParentId = shop.Id, Type = "Top", Order = 5 },
                new Menu { Title = "Cart", Link = "shop-cart.html", ParentId = shop.Id, Type = "Top", Order = 6 },
                new Menu { Title = "Checkout", Link = "shop-checkout.html", ParentId = shop.Id, Type = "Top", Order = 7 },
                new Menu { Title = "Wishlist", Link = "wishlist.html", ParentId = shop.Id, Type = "Top", Order = 8 },
                new Menu { Title = "Login", Link = "shop-login.html", ParentId = shop.Id, Type = "Top", Order = 9 },
                new Menu { Title = "Registration", Link = "shop-registration.html", ParentId = shop.Id, Type = "Top", Order = 10 }
            );

            // =============================
            // 5️⃣ BLOG CHILDREN (LEVEL 2 & 3)
            // =============================

            var pageLayout = new Menu { Title = "Page Layout", ParentId = blog.Id, Type = "Top", Order = 1 };
            var blogSidebar = new Menu { Title = "Blog Sidebar", ParentId = blog.Id, Type = "Top", Order = 2 };

            _dbContext.Menus.AddRange(pageLayout, blogSidebar);
            await _dbContext.SaveChangesAsync();

            _dbContext.Menus.AddRange(
                new Menu { Title = "Blog List", Link = "blog-list-no-sidebar.html", ParentId = pageLayout.Id, Type = "Top", Order = 1 },
                new Menu { Title = "Blog Grid", Link = "blog-grid-no-sidebar.html", ParentId = pageLayout.Id, Type = "Top", Order = 2 },
                new Menu { Title = "Blog Grid Wide", Link = "blog-grid-wide.html", ParentId = pageLayout.Id, Type = "Top", Order = 3 }
            );

            // =============================
            // 6️⃣ POST LAYOUT (MEGA MENU)
            // =============================

            var sideBar = new Menu { Title = "Side Bar", ParentId = postLayout.Id, Type = "Top", Order = 1 };
            var postTypes = new Menu { Title = "Post Types", ParentId = postLayout.Id, Type = "Top", Order = 2 };
            var multipleMedia = new Menu { Title = "Multiple Media", ParentId = postLayout.Id, Type = "Top", Order = 3 };

            _dbContext.Menus.AddRange(sideBar, postTypes, multipleMedia);
            await _dbContext.SaveChangesAsync();

            _dbContext.Menus.AddRange(
                new Menu { Title = "Post Left Sidebar", Link = "post-left-sidebar.html", ParentId = sideBar.Id, Type = "Top", Order = 1 },
                new Menu { Title = "Post Right Sidebar", Link = "post-right-sidebar.html", ParentId = sideBar.Id, Type = "Top", Order = 2 },
                new Menu { Title = "Post No Sidebar", Link = "post-no-sidebar.html", ParentId = sideBar.Id, Type = "Top", Order = 3 }
            );

            await _dbContext.SaveChangesAsync();

        }

    }
}
