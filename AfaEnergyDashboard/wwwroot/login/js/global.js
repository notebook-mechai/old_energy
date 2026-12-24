
//change color of menu item when click
$(".header-menu .nav-menu ul li a").click(function () {
    $(".header-menu .nav-menu ul li a").removeClass('active');
    $(this).addClass('active');
})

$(".mobile-menu a").click(function () {
    $(".mobile-menu a").removeClass('active');
    $(this).addClass('active');
})



//change arrow of menu item when click (mobile)
$(".menu-title").click(function () {
    $(this).toggleClass("active");
    var arrow = $(this).children("svg");
    if (arrow.hasClass("fa-chevron-down")) {
        arrow.removeClass("fa-chevron-down")
        arrow.addClass("fa-chevron-up")
    }
    else {
        arrow.removeClass("fa-chevron-up")
        arrow.addClass("fa-chevron-down")
    }
})



//show and hide filters on click
$(".m-accordion").click(function () {
    $(this).siblings(".filter-sub-menu-ul").toggleClass("show");
    $(this).siblings(".filter-sub-menu-ul").children(".filter-sub-menu-ul").toggleClass("show");
})


//show filters on click (mobile)
$(".filter-btn").click(function () {
    $(this).siblings(".filters").addClass("show");
})

//close filters on click (mobile)
$(".btn-close").click(function () {
    $(this).parent(".filters").removeClass("show");
})




//active sub-menu when hover on nav-tabs of bootstrap
jQuery(document).ready(function ($) {
    $('.nav-pills button').hover(function () {
        $('.nav-pills button').removeClass('active');
        $('.nav-pills button').attr('aria-selected', 'false');
        $(this).addClass('active');
        $(this).attr('aria-selected', 'true');
        $(".tab-pane").removeClass("show");
        $(".tab-pane").removeClass("active");
        var dataTarget = $(this).attr("data-bs-target");
        $(`div${dataTarget}`).addClass("show");
        $(`div${dataTarget}`).addClass("active");
    });
});


//hide social media in login page when height is under 600px
var loginHeight = $(".body-container").height();
if (loginHeight < 600) {
    $(".social-media").hide();
}


//similar-products slider in index page
const nextIcon = '<img src="/site/images/icons/512/left-arrow-2.png"/>';
const prevIcon = '<img src="/site/images/icons/512/right-arrow-2.png"/>';

$('.similar-products-slider').owlCarousel({
    rtl: true,
    loop: true,
    margin: 1,
    nav: true,
    navText: [
        nextIcon,
        prevIcon
    ],
    dots: false,
    autoplay: false,
    autoplayTimeout: 4000,
    autoplayHoverPause: true,
    responsive: {
        0: {
            items: 1
        },
        400: {
            items: 2
        },
        576: {
            items: 3
        },
        768: {
            items: 3
        },
        992: {
            items: 4
        },
        1200: {
            items: 5
        },
        1300: {
            items: 5
        },
        1400: {
            items: 6
        }
    },

})

const element = document.getElementsByClassName('sum-price');
if (element.length != 0) {
    let sum = 0;
    $(".sum-price").each(function () {
        sum = sum + parseInt($(this).text());
        $(".pay-price-sum").text(sum);
    });
} else {
    $(".pay-price-sum").text(0);
}



$(".counting.pd .decrease").click(function () {
    if (parseInt($(this).siblings(".count").text()) == 0) {
        // $(this).parent(".counting.pd").css("display", "none");
        $(this).parent(".counting.pd").siblings(".shopping-cart").css("display", "flex");
        $(this).parent(".counting.pd").siblings(".add-to-cart").css("display", "flex");
    }
})



