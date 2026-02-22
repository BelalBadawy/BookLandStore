using BookLand.Domain.Entities;
using BookLand.Domain.Enums;
using BookLand.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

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
            await SeedBookCategoriesAsync();
            await SeedBannersAsync();
        }

        private async Task SeedMenusAsync()
        {

            if (await _dbContext.Menus.AnyAsync())
                return;

            // =============================
            // 1️⃣ TOP LEVEL MENUS
            // =============================

            var home = new Menu { Title = "Home", Type = "Top", SortOrder = 1 };
            var pages = new Menu { Title = "Pages", Type = "Top", SortOrder = 2 };
            var shop = new Menu { Title = "Shop", Type = "Top", SortOrder = 3 };
            var blog = new Menu { Title = "Blog", Type = "Top", SortOrder = 4 };
            var postLayout = new Menu { Title = "Post Layout", Type = "Top", SortOrder = 5 };
            var contact = new Menu { Title = "Contact Us", Link = "contact-us.html", Type = "Top", SortOrder = 6 };

            _dbContext.Menus.AddRange(home, pages, shop, blog, postLayout, contact);
            await _dbContext.SaveChangesAsync(); // IDs GENERATED HERE

            // =============================
            // 2️⃣ HOME CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "Home 1", Link = "index.html", ParentId = home.Id, Type = "Top", SortOrder = 1 },
                new Menu { Title = "Home 2", Link = "index-2.html", ParentId = home.Id, Type = "Top", SortOrder = 2 },
                new Menu { Title = "Home 3", Link = "index-3.html", ParentId = home.Id, Type = "Top", SortOrder = 3 }
            );

            // =============================
            // 3️⃣ PAGES CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "About Us", Link = "about-us.html", ParentId = pages.Id, Type = "Top", SortOrder = 1 },
                new Menu { Title = "My Profile", Link = "my-profile.html", ParentId = pages.Id, Type = "Top", SortOrder = 2 },
                new Menu { Title = "Services", Link = "services.html", ParentId = pages.Id, Type = "Top", SortOrder = 3 },
                new Menu { Title = "FAQ's", Link = "faq.html", ParentId = pages.Id, Type = "Top", SortOrder = 4 },
                new Menu { Title = "Help Desk", Link = "help-desk.html", ParentId = pages.Id, Type = "Top", SortOrder = 5 },
                new Menu { Title = "Coming Soon", Link = "coming-soon.html", ParentId = pages.Id, Type = "Top", SortOrder = 6 },
                new Menu { Title = "Pricing", Link = "pricing.html", ParentId = pages.Id, Type = "Top", SortOrder = 7 },
                new Menu { Title = "Privacy Policy", Link = "privacy-policy.html", ParentId = pages.Id, Type = "Top", SortOrder = 8 },
                new Menu { Title = "Under Construction", Link = "under-construction.html", ParentId = pages.Id, Type = "Top", SortOrder = 9 },
                new Menu { Title = "Error 404", Link = "error-404.html", ParentId = pages.Id, Type = "Top", SortOrder = 10 }
            );

            // =============================
            // 4️⃣ SHOP CHILDREN
            // =============================

            _dbContext.Menus.AddRange(
                new Menu { Title = "Shop Grid", Link = "books-grid-view.html", ParentId = shop.Id, Type = "Top", SortOrder = 1 },
                new Menu { Title = "Shop Grid Sidebar", Link = "books-grid-view-sidebar.html", ParentId = shop.Id, Type = "Top", SortOrder = 2 },
                new Menu { Title = "Shop List", Link = "books-list.html", ParentId = shop.Id, Type = "Top", SortOrder = 3 },
                new Menu { Title = "Shop List Sidebar", Link = "books-list-view-sidebar.html", ParentId = shop.Id, Type = "Top", SortOrder = 4 },
                new Menu { Title = "Shop Detail", Link = "books-detail.html", ParentId = shop.Id, Type = "Top", SortOrder = 5 },
                new Menu { Title = "Cart", Link = "shop-cart.html", ParentId = shop.Id, Type = "Top", SortOrder = 6 },
                new Menu { Title = "Checkout", Link = "shop-checkout.html", ParentId = shop.Id, Type = "Top", SortOrder = 7 },
                new Menu { Title = "Wishlist", Link = "wishlist.html", ParentId = shop.Id, Type = "Top", SortOrder = 8 },
                new Menu { Title = "Login", Link = "shop-login.html", ParentId = shop.Id, Type = "Top", SortOrder = 9 },
                new Menu { Title = "Registration", Link = "shop-registration.html", ParentId = shop.Id, Type = "Top", SortOrder = 10 }
            );

            // =============================
            // 5️⃣ BLOG CHILDREN (LEVEL 2 & 3)
            // =============================

            var pageLayout = new Menu { Title = "Page Layout", ParentId = blog.Id, Type = "Top", SortOrder = 1 };
            var blogSidebar = new Menu { Title = "Blog Sidebar", ParentId = blog.Id, Type = "Top", SortOrder = 2 };

            _dbContext.Menus.AddRange(pageLayout, blogSidebar);
            await _dbContext.SaveChangesAsync();

            _dbContext.Menus.AddRange(
                new Menu { Title = "Blog List", Link = "blog-list-no-sidebar.html", ParentId = pageLayout.Id, Type = "Top", SortOrder = 1 },
                new Menu { Title = "Blog Grid", Link = "blog-grid-no-sidebar.html", ParentId = pageLayout.Id, Type = "Top", SortOrder = 2 },
                new Menu { Title = "Blog Grid Wide", Link = "blog-grid-wide.html", ParentId = pageLayout.Id, Type = "Top", SortOrder = 3 }
            );

            // =============================
            // 6️⃣ POST LAYOUT (MEGA MENU)
            // =============================

            var sideBar = new Menu { Title = "Side Bar", ParentId = postLayout.Id, Type = "Top", SortOrder = 1 };
            var postTypes = new Menu { Title = "Post Types", ParentId = postLayout.Id, Type = "Top", SortOrder = 2 };
            var multipleMedia = new Menu { Title = "Multiple Media", ParentId = postLayout.Id, Type = "Top", SortOrder = 3 };

            _dbContext.Menus.AddRange(sideBar, postTypes, multipleMedia);
            await _dbContext.SaveChangesAsync();

            _dbContext.Menus.AddRange(
                new Menu { Title = "Post Left Sidebar", Link = "post-left-sidebar.html", ParentId = sideBar.Id, Type = "Top", SortOrder = 1 },
                new Menu { Title = "Post Right Sidebar", Link = "post-right-sidebar.html", ParentId = sideBar.Id, Type = "Top", SortOrder = 2 },
                new Menu { Title = "Post No Sidebar", Link = "post-no-sidebar.html", ParentId = sideBar.Id, Type = "Top", SortOrder = 3 }
            );

            await _dbContext.SaveChangesAsync();

        }

        private async Task SeedBookCategoriesAsync()
        {
            if (await _dbContext.Categories.AnyAsync())
                return;

            // =============================
            // 1️⃣ ROOT CATEGORIES
            // =============================

            var fiction = new Category { Name = "Fiction", Slug = "fiction", SortOrder = 1 };
            var nonFiction = new Category { Name = "Non-Fiction", Slug = "non-fiction", SortOrder = 2 };
            var children = new Category { Name = "Children & Young Adult", Slug = "children-young-adult", SortOrder = 3 };
            var academic = new Category { Name = "Academic & Education", Slug = "academic-education", SortOrder = 4 };
            var religion = new Category { Name = "Religion & Spirituality", Slug = "religion-spirituality", SortOrder = 5 };
            var language = new Category { Name = "Languages & Dictionaries", Slug = "languages-dictionaries", SortOrder = 6 };

            _dbContext.Categories.AddRange(
                fiction, nonFiction, children, academic, religion, language
            );

            await _dbContext.SaveChangesAsync();

            // =============================
            // 2️⃣ FICTION
            // =============================

            _dbContext.Categories.AddRange(
                new Category { Name = "Fantasy", Slug = "fantasy", ParentId = fiction.Id, SortOrder = 1 },
                new Category { Name = "Science Fiction", Slug = "science-fiction", ParentId = fiction.Id, SortOrder = 2 },
                new Category { Name = "Mystery & Thriller", Slug = "mystery-thriller", ParentId = fiction.Id, SortOrder = 3 },
                new Category { Name = "Romance", Slug = "romance", ParentId = fiction.Id, SortOrder = 4 },
                new Category { Name = "Horror", Slug = "horror", ParentId = fiction.Id, SortOrder = 5 },
                new Category { Name = "Historical Fiction", Slug = "historical-fiction", ParentId = fiction.Id, SortOrder = 6 },
                new Category { Name = "Literary Fiction", Slug = "literary-fiction", ParentId = fiction.Id, SortOrder = 7 },
                new Category { Name = "Graphic Novels", Slug = "graphic-novels", ParentId = fiction.Id, SortOrder = 8 }
            );

            // =============================
            // 3️⃣ NON-FICTION
            // =============================

            var business = new Category { Name = "Business & Economics", Slug = "business-economics", ParentId = nonFiction.Id, SortOrder = 1 };
            var selfHelp = new Category { Name = "Self-Help & Personal Development", Slug = "self-help", ParentId = nonFiction.Id, SortOrder = 2 };
            var biography = new Category { Name = "Biography & Memoir", Slug = "biography-memoir", ParentId = nonFiction.Id, SortOrder = 3 };
            var history = new Category { Name = "History", Slug = "history", ParentId = nonFiction.Id, SortOrder = 4 };
            var health = new Category { Name = "Health & Wellness", Slug = "health-wellness", ParentId = nonFiction.Id, SortOrder = 5 };
            var politics = new Category { Name = "Politics & Society", Slug = "politics-society", ParentId = nonFiction.Id, SortOrder = 6 };

            _dbContext.Categories.AddRange(
                business, selfHelp, biography, history, health, politics
            );

            await _dbContext.SaveChangesAsync();

            _dbContext.Categories.AddRange(
                new Category { Name = "Marketing", Slug = "marketing", ParentId = business.Id, SortOrder = 1 },
                new Category { Name = "Finance", Slug = "finance", ParentId = business.Id, SortOrder = 2 },
                new Category { Name = "Entrepreneurship", Slug = "entrepreneurship", ParentId = business.Id, SortOrder = 3 },

                new Category { Name = "Motivation", Slug = "motivation", ParentId = selfHelp.Id, SortOrder = 1 },
                new Category { Name = "Leadership", Slug = "leadership", ParentId = selfHelp.Id, SortOrder = 2 },

                new Category { Name = "World History", Slug = "world-history", ParentId = history.Id, SortOrder = 1 },
                new Category { Name = "Middle East History", Slug = "middle-east-history", ParentId = history.Id, SortOrder = 2 }
            );

            // =============================
            // 4️⃣ CHILDREN & YA
            // =============================

            _dbContext.Categories.AddRange(
                new Category { Name = "Picture Books", Slug = "picture-books", ParentId = children.Id, SortOrder = 1 },
                new Category { Name = "Early Readers", Slug = "early-readers", ParentId = children.Id, SortOrder = 2 },
                new Category { Name = "Middle Grade", Slug = "middle-grade", ParentId = children.Id, SortOrder = 3 },
                new Category { Name = "Young Adult Fiction", Slug = "young-adult-fiction", ParentId = children.Id, SortOrder = 4 }
            );

            // =============================
            // 5️⃣ ACADEMIC & EDUCATION
            // =============================

            var cs = new Category { Name = "Computer Science", Slug = "computer-science", ParentId = academic.Id, SortOrder = 1 };
            var engineering = new Category { Name = "Engineering", Slug = "engineering", ParentId = academic.Id, SortOrder = 2 };
            var medical = new Category { Name = "Medical Sciences", Slug = "medical-sciences", ParentId = academic.Id, SortOrder = 3 };
            var law = new Category { Name = "Law", Slug = "law", ParentId = academic.Id, SortOrder = 4 };

            _dbContext.Categories.AddRange(cs, engineering, medical, law);
            await _dbContext.SaveChangesAsync();

            _dbContext.Categories.AddRange(
                new Category { Name = "Software Engineering", Slug = "software-engineering", ParentId = cs.Id, SortOrder = 1 },
                new Category { Name = "Artificial Intelligence", Slug = "artificial-intelligence", ParentId = cs.Id, SortOrder = 2 },
                new Category { Name = "Data Science", Slug = "data-science", ParentId = cs.Id, SortOrder = 3 },

                new Category { Name = "Civil Engineering", Slug = "civil-engineering", ParentId = engineering.Id, SortOrder = 1 },
                new Category { Name = "Electrical Engineering", Slug = "electrical-engineering", ParentId = engineering.Id, SortOrder = 2 },

                new Category { Name = "Medicine", Slug = "medicine", ParentId = medical.Id, SortOrder = 1 },
                new Category { Name = "Pharmacy", Slug = "pharmacy", ParentId = medical.Id, SortOrder = 2 }
            );

            // =============================
            // 6️⃣ RELIGION & SPIRITUALITY
            // =============================

            _dbContext.Categories.AddRange(
                new Category { Name = "Islamic Books", Slug = "islamic-books", ParentId = religion.Id, SortOrder = 1 },
                new Category { Name = "Christianity", Slug = "christianity", ParentId = religion.Id, SortOrder = 2 },
                new Category { Name = "Judaism", Slug = "judaism", ParentId = religion.Id, SortOrder = 3 },
                new Category { Name = "Comparative Religion", Slug = "comparative-religion", ParentId = religion.Id, SortOrder = 4 }
            );

            // =============================
            // 7️⃣ LANGUAGES
            // =============================

            _dbContext.Categories.AddRange(
                new Category { Name = "Arabic Language", Slug = "arabic-language", ParentId = language.Id, SortOrder = 1 },
                new Category { Name = "English Language", Slug = "english-language", ParentId = language.Id, SortOrder = 2 },
                new Category { Name = "French Language", Slug = "french-language", ParentId = language.Id, SortOrder = 3 },
                new Category { Name = "Dictionaries", Slug = "dictionaries", ParentId = language.Id, SortOrder = 4 }
            );

            await _dbContext.SaveChangesAsync();
        }

        private async Task SeedBannersAsync()
        {
            if (await _dbContext.Banners.AnyAsync())
                return;

            _dbContext.Banners.AddRange(
                new Banner
                {
                    Title = "Summer Reading Collection",
                    Subtitle = "Refresh your bookshelf with our summer picks!",
                    Description = "Discover the best books for your summer vacation.",
                    ImagePath = "images/banners/summer-banner.jpg",
                    DisplayOrder = 1,
                    Url = "/category/fiction",
                    Position = BannerPosition.HomeTop,
                    PageTarget = BannerPageTarget.HomePage,
                    IsActive = true,
                    StartDate = DateTime.UtcNow.AddDays(-7),
                    EndDate = DateTime.UtcNow.AddMonths(3)
                },
                new Banner
                {
                    Title = "Academic Excellence",
                    Subtitle = "Up to 30% off on all textbooks",
                    Description = "Back to school season is here. Get your textbooks ready.",
                    ImagePath = "images/banners/academic-banner.jpg",
                    DisplayOrder = 2,
                    Url = "/category/academic-education",
                    Position = BannerPosition.HomeMiddle,
                    PageTarget = BannerPageTarget.HomePage,
                    IsActive = true
                },
                new Banner
                {
                    Title = "Join Our Newsletter",
                    Subtitle = "Stay updated with latest releases",
                    ImagePath = "images/banners/newsletter-banner.jpg",
                    DisplayOrder = 1,
                    Url = "/newsletter-signup",
                    Position = BannerPosition.Sidebar,
                    PageTarget = BannerPageTarget.SpecificCategory,
                    IsActive = true
                }
            );

            await _dbContext.SaveChangesAsync();
        }

    }
}
