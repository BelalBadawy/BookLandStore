// Ensure jQuery and other plugins are loaded before this file runs
// wwwroot/js/bookland.js

/**
Core script to handle the entire theme and core functions
**/

window.initializeTooltip = function () {
    if (typeof tippy !== 'undefined') {
        tippy("[data-tippy-content]");
    }
};


window.initializeBootstrapTooltips = function () {
    console.log('Initializing Bootstrap tooltips...');
    if (typeof bootstrap !== 'undefined' && bootstrap.Tooltip) {
        // Dispose existing tooltips first to avoid duplicates/orphans
        var existingTooltips = document.querySelectorAll('.tooltip');
        existingTooltips.forEach(function (t) { t.remove(); });

        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            // Clean up existing instance if any
            var existing = bootstrap.Tooltip.getInstance(tooltipTriggerEl);
            if (existing) existing.dispose();

            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }
};


var Bookland = function () {
    /* Search Bar ============ */
    siteUrl = '';

    var screenWidth = $(window).width();

    var homeSearch = function () {
        'use strict';
        /* top search in header on click function */
        var quikSearch = jQuery("#quik-search-btn");
        var quikSearchRemove = jQuery("#quik-search-remove");

        quikSearch.on('click', function () {
            jQuery('.dz-quik-search').fadeIn(500);
            jQuery('.dz-quik-search').addClass('On');
        });

        quikSearchRemove.on('click', function () {
            jQuery('.dz-quik-search').fadeOut(500);
            jQuery('.dz-quik-search').removeClass('On');
        });
        /* top search in header on click function End*/
    }

    /* WOW ANIMATION ============ */
    var wow_animation = function () {
        if ($('.wow').length > 0) {
            var wow = new WOW(
                {
                    boxClass: 'wow',      // animated element css class (default is wow)
                    animateClass: 'animated', // animation css class (default is animated)
                    offset: 50,          // distance to the element when triggering the animation (default is 0)
                    mobile: false       // trigger animations on mobile devices (true is default)
                });
            wow.init();
        }
    }

    /* One Page Layout ============ */
    var onePageLayout = function () {
        'use strict';
        var headerHeight = parseInt($('.onepage').css('height'), 10);

        $(".scroll").unbind().on('click', function (event) {
            event.preventDefault();

            if (this.hash !== "") {
                var hash = this.hash;
                var seactionPosition = $(hash).offset().top;
                var headerHeight = parseInt($('.onepage').css('height'), 10);


                $('body').scrollspy({ target: ".navbar", offset: headerHeight + 2 });

                var scrollTopPosition = seactionPosition - (headerHeight);

                $('html, body').animate({
                    scrollTop: scrollTopPosition
                }, 800, function () {

                });
            }
        });
        $('body').scrollspy({ target: ".navbar", offset: headerHeight + 2 });
    }

    /* Header Height ============ */
    var handleResizeElement = function () {
        var headerTop = 0;
        var headerNav = 0;

        $('.header .sticky-header').removeClass('is-fixed');
        $('.header').removeAttr('style');

        if (jQuery('.header .top-bar').length > 0 && screenWidth > 991) {
            headerTop = parseInt($('.header .top-bar').outerHeight());
        }

        if (jQuery('.header').length > 0) {
            headerNav = parseInt($('.header').height());
            headerNav = (headerNav == 0) ? parseInt($('.header .main-bar').outerHeight()) : headerNav;
        }

        var headerHeight = headerNav + headerTop;

        jQuery('.header').css('height', headerHeight);
    }

    var handleResizeElementOnResize = function () {
        var headerTop = 0;
        var headerNav = 0;

        $('.header .sticky-header').removeClass('is-fixed');
        $('.header').removeAttr('style');


        setTimeout(function () {

            if (jQuery('.header .top-bar').length > 0 && screenWidth > 991) {
                headerTop = parseInt($('.header .top-bar').outerHeight());
            }

            if (jQuery('.header').length > 0) {
                headerNav = parseInt($('.header').height());
                headerNav = (headerNav == 0) ? parseInt($('.header .main-bar').outerHeight()) : headerNav;
            }

            var headerHeight = headerNav + headerTop;

            jQuery('.header').css('height', headerHeight);

        }, 500);
    }

    /* Load File ============ */
    var dzTheme = function () {
        'use strict';
        var loadingImage = '<img src="images/loading.gif">';
        jQuery('.dzload').each(function () {
            var dzsrc = siteUrl + $(this).attr('dzsrc');
            //jQuery(this).html(loadingImage);
            jQuery(this).hide(function () {
                jQuery(this).load(dzsrc, function () {
                    jQuery(this).fadeIn('slow');
                });
            })

        });


        if (screenWidth <= 991) {
            jQuery('.navbar-nav > li > a, .sub-menu > li > a').unbind().on('click', function (e) {
                if (jQuery(this).parent().hasClass('open')) {
                    jQuery(this).parent().removeClass('open');
                }
                else {
                    jQuery(this).parent().parent().find('li').removeClass('open');
                    jQuery(this).parent().addClass('open');
                }
            });
        }

        jQuery('.menu-btn, .openbtn').on('click', function () {
            jQuery('.contact-sidebar').addClass('active');
        });
        jQuery('.menu-close').on('click', function () {
            jQuery('.contact-sidebar').removeClass('active');
            jQuery('.menu-btn').removeClass('open');
        });

    }

    /* Magnific Popup ============ */
    var MagnificPopup = function () {
        'use strict';

        if (jQuery('.mfp-gallery').length > 0) {
            /* magnificPopup function */
            jQuery('.mfp-gallery').magnificPopup({
                delegate: '.mfp-link',
                type: 'image',
                tLoading: 'Loading image #%curr%...',
                mainClass: 'mfp-img-mobile',
                gallery: {
                    enabled: true,
                    navigateByImgClick: true,
                    preload: [0, 1] // Will preload 0 - before current, and 1 after the current image
                },
                image: {
                    tError: '<a href="%url%">The image #%curr%</a> could not be loaded.',
                    titleSrc: function (item) {
                        return item.el.attr('title') + '<small></small>';
                    }
                }
            });
            /* magnificPopup function end */
        }

        if (jQuery('.mfp-video').length > 0) {
            /* magnificPopup for Play video function */
            jQuery('.mfp-video').magnificPopup({
                type: 'iframe',
                iframe: {
                    markup: '<div class="mfp-iframe-scaler">' +
                        '<div class="mfp-close"></div>' +
                        '<iframe class="mfp-iframe" frameborder="0" allowfullscreen></iframe>' +
                        '<div class="mfp-title">Some caption</div>' +
                        '</div>'
                },
                callbacks: {
                    markupParse: function (template, values, item) {
                        values.title = item.el.attr('title');
                    }
                }
            });

        }

        if (jQuery('.popup-youtube, .popup-vimeo, .popup-gmaps').length > 0) {
            /* magnificPopup for Play video function end */
            $('.popup-youtube, .popup-vimeo, .popup-gmaps').magnificPopup({
                disableOn: 700,
                type: 'iframe',
                mainClass: 'mfp-fade',
                removalDelay: 160,
                preloader: false,

                fixedContentPos: false
            });

        }

    }

    /* Scroll To Top ============ */
    var scrollTop = function () {
        'use strict';
        var scrollTop = jQuery("button.scroltop");
        /* page scroll top on click function */
        scrollTop.on('click', function () {
            jQuery("html, body").animate({
                scrollTop: 0
            }, 1000);
            return false;
        })

        jQuery(window).bind("scroll", function () {
            var scroll = jQuery(window).scrollTop();
            if (scroll > 900) {
                jQuery("button.scroltop").fadeIn(1000);
            } else {
                jQuery("button.scroltop").fadeOut(1000);
            }
        });
        /* page scroll top on click function end*/
    }

    /* Header Fixed ============ */
    var headerFix = function () {
        'use strict';
        /* Main navigation fixed on top  when scroll down function custom */
        jQuery(window).on('scroll', function () {
            if (jQuery('.sticky-header').length > 0) {
                var menu = jQuery('.sticky-header');
                if ($(window).scrollTop() > menu.offset().top) {
                    menu.addClass('is-fixed');
                } else {
                    menu.removeClass('is-fixed');
                }
            }
        });
        /* Main navigation fixed on top  when scroll down function custom end*/
    }

    /* Masonry Box ============ */
    var masonryBox = function () {
        'use strict';
        /* masonry by  = bootstrap-select.min.js */
        if (jQuery('#masonry, .masonry').length > 0) {
            var self = jQuery("#masonry, .masonry");

            if (jQuery('.card-container').length > 0) {
                var gutterEnable = self.data('gutter');

                var gutter = (self.data('gutter') === undefined) ? 0 : self.data('gutter');
                gutter = parseInt(gutter);


                var columnWidthValue = (self.attr('data-column-width') === undefined) ? '' : self.attr('data-column-width');
                if (columnWidthValue != '') { columnWidthValue = parseInt(columnWidthValue); }

                self.imagesLoaded(function () {
                    self.masonry({
                        //gutter: gutter,
                        //columnWidth:columnWidthValue, 
                        gutterWidth: 15,
                        isAnimated: true,
                        itemSelector: ".card-container",
                        //percentPosition: true
                    });

                });
            }
        }
        if (jQuery('.filters').length) {
            jQuery(".filters li:first").addClass('active');

            jQuery(".filters").on("click", "li", function () {
                jQuery('.filters li').removeClass('active');
                jQuery(this).addClass('active');

                var filterValue = $(this).attr("data-filter");
                self.isotope({ filter: filterValue });
            });
        }
        /* masonry by  = bootstrap-select.min.js end */
    }

    /* Counter Number ============ */
    var counter = function () {
        if (jQuery('.counter').length) {
            jQuery('.counter').counterUp({
                delay: 10,
                time: 3000
            });
        }
    }

    /* Video Popup ============ */
    var handleVideo = function () {
        /* Video responsive function */
        jQuery('iframe[src*="youtube.com"]').wrap('<div class="embed-responsive embed-responsive-16by9"></div>');
        jQuery('iframe[src*="vimeo.com"]').wrap('<div class="embed-responsive embed-responsive-16by9"></div>');
        /* Video responsive function end */
    }

    /* Gallery Filter ============ */
    var handleFilterMasonary = function () {
        /* gallery filter activation = jquery.mixitup.min.js */
        if (jQuery('#image-gallery-mix').length) {
            jQuery('.gallery-filter').find('li').each(function () {
                $(this).addClass('filter');
            });
            jQuery('#image-gallery-mix').mixItUp();
        };
        if (jQuery('.gallery-filter.masonary').length) {
            jQuery('.gallery-filter.masonary').on('click', 'span', function () {
                var selector = $(this).parent().attr('data-filter');
                jQuery('.gallery-filter.masonary span').parent().removeClass('active');
                jQuery(this).parent().addClass('active');
                jQuery('#image-gallery-isotope').isotope({ filter: selector });
                return false;
            });
        }
        /* gallery filter activation = jquery.mixitup.min.js */
    }

    /* Resizebanner ============ */
    var handleBannerResize = function () {
        $(".full-height").css("height", $(window).height());
    }

    /* BGEFFECT ============ */
    var reposition = function () {
        'use strict';
        var modal = jQuery(this),
            dialog = modal.find('.modal-dialog');
        modal.css('display', 'block');

        /* Dividing by two centers the modal exactly, but dividing by three 
         or four works better for larger screens.  */
        dialog.css("margin-top", Math.max(0, (jQuery(window).height() - dialog.height()) / 2));
    }

    var handelResize = function () {

        /* Reposition when the window is resized */
        jQuery(window).on('resize', function () {
            jQuery('.modal:visible').each(reposition);


        });
    }

    /* Countdown ============ */
    var handleCountDown = function (WebsiteLaunchDate) {
        /* Time Countr Down Js */
        if ($(".countdown").length) {
            $('.countdown').countdown({ date: WebsiteLaunchDate + ' 23:5' }, function () {
                $('.countdown').text('we are live');
            });
        }
        /* Time Countr Down Js End */
    }

    /* Website Launch Date */
    var WebsiteLaunchDate = new Date();
    monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    WebsiteLaunchDate.setMonth(WebsiteLaunchDate.getMonth() + 1);
    WebsiteLaunchDate = WebsiteLaunchDate.getDate() + " " + monthNames[WebsiteLaunchDate.getMonth()] + " " + WebsiteLaunchDate.getFullYear();
    /* Website Launch Date END */
    var handleFinalCountDown = function () {
        if (jQuery('.countdown-timer').length > 0) {
            var startTime = new Date(); // Put your website start time here
            startTime = startTime.getTime();

            var currentTime = new Date();
            currentTime = currentTime.getTime();

            var endTime = new Date(WebsiteLaunchDate); // Put your website end time here			
            endTime = endTime.getTime();

            $('.countdown-timer').final_countdown({

                'start': (startTime / 1000),
                'end': (endTime / 1000),
                'now': (currentTime / 1000),
                selectors: {
                    value_seconds: '.clock-seconds .val',
                    canvas_seconds: 'canvas-seconds',
                    value_minutes: '.clock-minutes .val',
                    canvas_minutes: 'canvas-minutes',
                    value_hours: '.clock-hours .val',
                    canvas_hours: 'canvas-hours',
                    value_days: '.clock-days .val',
                    canvas_days: 'canvas-days'
                },
                seconds: {
                    //borderColor:'#c90103',
                    borderColor: $('.type-seconds').attr('data-border-color'),
                    borderWidth: '5',
                },
                minutes: {
                    //borderColor:'#c90103',
                    borderColor: $('.type-minutes').attr('data-border-color'),
                    borderWidth: '5'
                },
                hours: {
                    //borderColor:'#c90103',
                    borderColor: $('.type-hours').attr('data-border-color'),
                    borderWidth: '5'
                },
                days: {
                    //borderColor:'#c90103',
                    borderColor: $('.type-days').attr('data-border-color'),
                    borderWidth: '5'
                }
            });
        }
    }
    var boxHover = function () {
        jQuery('.box-hover').on('mouseenter', function () {
            var selector = jQuery(this).parent().parent();
            selector.find('.box-hover').removeClass('active');
            jQuery(this).addClass('active');
        });
    }

    var handleCurrentActive = function () {
        for (var nk = window.location,
            o = $("ul.navbar a").filter(function () {

                return this.href == nk;

            })
                .addClass("active")
                .parent()
                .addClass("active"); ;) {

            if (!o.is("li")) break;

            o = o.parent()
                .addClass("show")
                .parent('li')
                .addClass("active");
        }
    }

    /* Mini Cart Function*/
    var handleShopCart = function () {
        $(".remove").on('click', function () {
            $(this).closest(".mini_cart_item").hide('500');
        });
        $('.cart-btn').unbind().on('click', function () {
            $(".cart-list").slideToggle('slow');
        })

    }

    /* Range ============ */
    var priceslider = function () {
        if ($("#slider-tooltips").length > 0) {
            var tooltipSlider = document.getElementById('slider-tooltips');
            noUiSlider.create(tooltipSlider, {
                start: [40, 80],
                connect: true,
                tooltips: [wNumb({ decimals: 1 }), true],
                range: {
                    'min': 0,
                    'max': 100
                }
            });
        }
    }

    /* handle Bootstrap Touch Spin ============ */
    var handleBootstrapTouchSpin = function () {
        if ($("input[name='demo_vertical2']").length > 0) {
            jQuery("input[name='demo_vertical2']").TouchSpin({
                verticalbuttons: true,
                verticalupclass: 'ti-plus',
                verticaldownclass: 'ti-minus'
            });
        }
        if ($(".quantity-input").length > 0) {
            jQuery(".quantity-input").TouchSpin({
                verticalbuttons: true,
                verticalupclass: 'ti-plus',
                verticaldownclass: 'ti-minus'
            });
        }
    }

    var handleSmartWizard = function () {
        if (jQuery('#smartwizard').length > 0) {
            $('#smartwizard').smartWizard();
        }
    }


    var handleSelectpicker = function () {
        if (jQuery('.default-select').length > 0) {
            jQuery('.default-select').selectpicker();
        }
    }

    var dzCategoryToggle = function () {
        jQuery('.category-toggle .toggle-btn').on('click', function () {
            $(".toggle-items").slideToggle("slow");
            jQuery(this).toggleClass('active');
        });

        /* accordion-button */

    }

    var heartBlast = function () {
        $(".heart").on("click", function () {
            $(this).toggleClass("heart-blast");
        });
    }

    /* Mini Cart Function*/
    var handleShopPannel = function () {
        $(".panel-btn").on('click', function () {
            $(".shop-filter").addClass('show');
        });
        $('.panel-close-btn').on('click', function () {
            $(".shop-filter").removeClass('show');
        })
    }

    var cartButton = function () {
        $(".item-close").on('click', function () {
            $(this).closest(".cart-item").hide('500');
        });
        $('.cart-btn').unbind().on('click', function () {
            $(".cart-list").slideToggle('slow');
        })

    }

    /* Mini Cart Function*/
    var handleHeaderMenuItem = function () {
        $(".menu-item").on('click', function () {
            $(".dzdrop-menu").toggleClass('show');
        });
    }

    /* handleSupport */
    var handleSupport = function () {
        var support = '<script id="DZScript" src="https://dzassets.s3.amazonaws.com/w3-global-2.0.js?token=W-2478e29fe9f1dec7107f88b5507c1da0"><\/script>';
        jQuery('body').append(support);
    }

    var setCurrentYear = function () {
        const currentDate = new Date();
        let currentYear = currentDate.getFullYear();

        let elements = document.getElementsByClassName('current-year');

        for (const element of elements) {
            element.innerHTML = currentYear;
        }
    }

    /* =========================================
       Added Swiper Initialization Logic
       ========================================= */
    var initSwipers = function () {
        'use strict';

        // service-silder-swiper
        if (jQuery('.main-swiper').length > 0) {
            var swiper = new Swiper(".main-swiper-thumb", {
                loop: true,
                spaceBetween: 10,
                slidesPerView: "auto",
                //freeMode: true,
                watchSlidesProgress: true,
                autoplay: {
                    delay: 1500,
                },
            });
            var swiper2 = new Swiper(".main-swiper", {
                loop: true,
                effect: "fade",
                speed: 1000,
                parallax: true,
                autoplay: {
                    delay: 1500,
                },
                pagination: {
                    el: ".swiper-pagination-five",
                    clickable: true,
                },
                thumbs: {
                    swiper: swiper,
                },
            });
        }

        if (jQuery('.main-swiper-two').length > 0) {
            var swiper = new Swiper(".main-swiper-thumb", {
                loop: true,
                spaceBetween: 10,
                slidesPerView: "auto",
                //freeMode: true,
                watchSlidesProgress: true,
                autoplay: {
                    delay: 1500,
                },
            });
            var swiper2 = new Swiper(".main-swiper-two", {
                loop: true,
                effect: "fade",
                speed: 1000,
                parallax: true,
                autoplay: {
                    delay: 1500,
                },
                pagination: {
                    el: ".swiper-pagination-five",
                    clickable: true,
                },
                thumbs: {
                    swiper: swiper,
                },
            });
        }


        // Testimonial Swiper
        if (jQuery('.testimonial-swiper').length > 0) {
            var swiperTestimonial = new Swiper('.testimonial-swiper', {
                slidesPerView: 3,
                spaceBetween: 30,
                loop: true,
                autoplay: {
                    delay: 3000,
                },
                navigation: {
                    nextEl: ".testimonial-button-next",
                    prevEl: ".testimonial-button-prev",
                },
                breakpoints: {
                    360: {
                        slidesPerView: 1,
                    },
                    600: {
                        slidesPerView: 1,
                    },
                    767: {
                        slidesPerView: 2,
                    },
                    1200: {
                        slidesPerView: 3,
                    },

                }
            });
        }

        if (jQuery('.book-swiper').length > 0) {
            var swiperBook = new Swiper('.book-swiper', {
                slidesPerView: 3,
                spaceBetween: 30,
                autoplay: {
                    delay: 4000,
                },
                navigation: {
                    nextEl: ".book-button-next",
                    prevEl: ".book-button-prev",
                },
                breakpoints: {
                    360: {
                        slidesPerView: 1,
                    },
                    600: {
                        slidesPerView: 1,
                    },
                    767: {
                        slidesPerView: 2,
                    },
                    991: {
                        slidesPerView: 2,
                    },
                    1200: {
                        slidesPerView: 3,
                    },
                    1680: {
                        slidesPerView: 3,
                    }
                }
            });
        }

        if (jQuery('.swiper-three').length > 0) {
            var swiper = new Swiper('.swiper-three', {
                slidesPerView: 1,
                centeredSlides: true,
                spaceBetween: 90,
                loop: true,
                pagination: {
                    el: ".swiper-pagination-three",
                    clickable: true,
                },
                autoplay: {
                    delay: 4500,
                },
                navigation: {
                    nextEl: ".swiper-button-next",
                    prevEl: ".swiper-button-prev",
                },
                breakpoints: {
                    320: {
                        slidesPerView: 1,
                    },
                    1200: {
                        slidesPerView: 1,
                    },
                    1680: {
                        slidesPerView: 1,
                    },
                }
            });
        }
        if (jQuery('.testimonial-swiper-2').length > 0) {
            var swiperTestimonial2 = new Swiper('.testimonial-swiper-2', {
                slidesPerView: 1.5,
                centeredSlides: true,
                spaceBetween: 95,
                loop: true,
                autoplay: {
                    delay: 4000,
                },
                breakpoints: {
                    320: {
                        slidesPerView: 1,
                    },
                    1200: {
                        slidesPerView: 1,
                    },
                    1680: {
                        slidesPerView: 1,
                    }
                }
            });
        }

        if (jQuery('.client-swiper').length > 0) {
            var swiper = new Swiper(".client-swiper", {
                slidesPerView: 5,
                autoplay: {
                    delay: 2000,
                },
                pagination: {
                    el: ".swiper-pagination",
                    clickable: true,
                },
                breakpoints: {
                    1600: {
                        slidesPerView: 5,
                    },
                    1400: {
                        slidesPerView: 4,
                    },
                    1200: {
                        slidesPerView: 3,
                    },
                    991: {
                        slidesPerView: 3,
                    },
                    591: {
                        slidesPerView: 2,
                    },
                    320: {
                        slidesPerView: 2,
                    },
                }
            });
        }

        if (jQuery('.swiper-two').length > 0) {
            var swiper = new Swiper('.swiper-two', {
                slidesPerView: 5,
                spaceBetween: 30,
                loop: true,
                autoplay: {
                    delay: 2500,
                },
                pagination: {
                    el: ".swiper-pagination",
                    clickable: true,
                },
                breakpoints: {
                    1200: {
                        slidesPerView: 5,
                    },
                    1024: {
                        slidesPerView: 4,
                    },
                    991: {
                        slidesPerView: 3,
                    },
                    767: {
                        slidesPerView: 3,
                        centeredSlides: true,
                    },
                    320: {
                        slidesPerView: 2,
                        spaceBetween: 15,
                        centeredSlides: true,
                    },
                }
            });
        }

        if (jQuery('.swiper-four').length > 0) {
            var swiper = new Swiper('.swiper-four', {
                slidesPerView: 5,
                centeredSlides: false,
                spaceBetween: 30,
                loop: true,
                pagination: {
                    el: ".swiper-pagination-two",
                },
                autoplay: {
                    delay: 3000,
                },
                navigation: {
                    nextEl: ".swiper-button-next",
                    prevEl: ".swiper-button-prev",
                },
                breakpoints: {
                    1200: {
                        slidesPerView: 5,
                    },
                    1191: {
                        slidesPerView: 4,
                    },
                    767: {
                        slidesPerView: 3,
                    },
                    591: {
                        slidesPerView: 2,
                        centeredSlides: true,
                    },
                    320: {
                        slidesPerView: 2,
                        spaceBetween: 15,
                        centeredSlides: true,
                    },
                }
            });
        }

        if (jQuery('.swiper-five').length > 0) {
            var swiper = new Swiper('.swiper-five', {
                slidesPerView: 2,
                spaceBetween: 20,
                loop: true,
                pagination: {
                    el: ".swiper-pagination-two",
                    clickable: true,
                },
                navigation: {
                    nextEl: ".swiper-button-next",
                    prevEl: ".swiper-button-prev",
                },
                breakpoints: {
                    1600: {
                        slidesPerView: 2,
                    },
                    1480: {
                        slidesPerView: 2,
                    },
                    1191: {
                        slidesPerView: 2,
                    },
                    1024: {
                        slidesPerView: 1,
                    },
                    320: {
                        slidesPerView: 1,
                    },
                }
            });
        }

        if (jQuery('.swiper-six').length > 0) {
            var swiper = new Swiper('.swiper-six', {
                slidesPerView: 8,
                spaceBetween: 20,
                loop: true,
                centeredSlides: true,
                breakpoints: {
                    1600: {
                        slidesPerView: 8,
                    },
                    1480: {
                        slidesPerView: 7,
                    },
                    1280: {
                        slidesPerView: 5,
                    },
                    1024: {
                        slidesPerView: 4,
                    },
                    991: {
                        slidesPerView: 4,
                    },
                    768: {
                        slidesPerView: 3,
                    },
                    600: {
                        slidesPerView: 2,
                    },
                    320: {
                        slidesPerView: 1,
                    },
                }
            });
        }

        if (jQuery('.swiper-seven').length > 0) {
            var swiper = new Swiper('.swiper-seven', {
                slidesPerView: 6,
                spaceBetween: 20,
                loop: true,
                breakpoints: {
                    1600: {
                        slidesPerView: 6,
                    },
                    1200: {
                        slidesPerView: 5,
                    },
                    1024: {
                        slidesPerView: 4,
                    },
                    991: {
                        slidesPerView: 3,
                    },
                    768: {
                        slidesPerView: 3,
                    },
                    600: {
                        slidesPerView: 2,
                    },
                    320: {
                        slidesPerView: 1,
                    },
                }
            });
        }

        if (jQuery('.blog-swiper').length > 0) {
            var swiper = new Swiper('.blog-swiper', {
                slidesPerView: 4,
                spaceBetween: 30,
                loop: true,
                autoplay: {
                    delay: 2500,
                },
                breakpoints: {
                    1200: {
                        slidesPerView: 4,
                    },
                    1024: {
                        slidesPerView: 3,
                    },
                    991: {
                        slidesPerView: 2,
                    },
                    600: {
                        slidesPerView: 2,
                    },
                    320: {
                        slidesPerView: 1,
                    },
                }
            });
        }

        // Blog slideshow Swiper ==
        if (jQuery('.blog-slideshow').length > 0) {
            var swiper = new Swiper('.blog-slideshow', {
                loop: true,
                spaceBetween: 0,
                slidesPerView: "auto",
                speed: 1500,
                autoplay: {
                    delay: 2000,
                },
                pagination: {
                    el: ".swiper-pagination",
                    clickable: true,
                },
            });
        }


        // Galley-Thumb-Swiper ======
        if ($('.galley-thumb-swiper').length > 0 && $('.galley-swiper').length > 0) {
            var swiper = new Swiper(".galley-thumb-swiper", {
                loop: false,
                spaceBetween: 10,
                slidesPerView: 4,
                freeMode: true,
                watchSlidesProgress: true,
            });

            var swiper2 = new Swiper(".galley-swiper", {
                loop: true,
                spaceBetween: 10,
                thumbs: {
                    swiper: swiper,
                },
            });
        }



        // StorySwiper
        if (jQuery('.status-swiper').length > 0) {
            var Statusswiper = new Swiper('.status-swiper', {
                loop: true,
                spaceBetween: 0,
                slidesPerView: "auto",
                speed: 1500,
                effect: "fade",

                autoplay: {
                    delay: 2000,
                },
                pagination: {
                    el: ".status-pagination",
                    clickable: true,
                },
            });

            // Attach click event to .post-status-btn using jQuery
            jQuery('.post-status-btn').on('click', function () {
                Statusswiper.slideTo(0); // Slide to the first slide
                Statusswiper.autoplay.start(); // Start autoplay
            });
        }
    }

    /* Function ============ */
    return {
        init: function () {
            boxHover();
            wow_animation();
            onePageLayout();
            dzTheme();
            homeSearch();
            MagnificPopup();
            scrollTop();
            headerFix();
            handleVideo();
            handleFilterMasonary();
            handleCountDown(WebsiteLaunchDate);
            handleBannerResize();
            handelResize();
            jQuery('.modal').on('show.bs.modal', reposition);
            priceslider();
            handleCurrentActive();
            handleShopCart();
            handleBootstrapTouchSpin();
            handleSelectpicker();
            handleSmartWizard();
            dzCategoryToggle();
            heartBlast();
            handleShopPannel();
            handleHeaderMenuItem();
            handleFinalCountDown();
            cartButton();
            setCurrentYear();
            handleSupport();
        },

        load: function () {
            counter();
            masonryBox();
            initSwipers(); // CALLING THE NEW SWIPER LOGIC HERE
        },

        resize: function () {
            screenWidth = $(window).width();
            dzTheme();
            handleFinalCountDown();
        }
    }

}();

// Expose functions to Blazor via window object
window.booklandInterop = {
    init: function () {
        Bookland.init();
    },
    load: function () {
        Bookland.load();
    },
    resize: function () {
        Bookland.resize();
    }
};