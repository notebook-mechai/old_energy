function signout() {
    $.confirm({
        theme: 'supervan',
        title: 'خروج از سیستم',
        content: 'آیا از سیستم خارج می شوید؟',
        rtl: true,
        buttons: {
            yes: {
                text: 'بله',
                action: function () {
                    location.href = '/Account/LogOut';
                    window.history.pushState(null, "", window.location.href);
                    window.onpopstate = function () {
                        window.location.href = '/Account/Login';
                    };
                }
            },
            no: {
                text: 'خیر'
            }
        }
    });
}

//xlarge / xl ==> col-md-12
//large / l ==> col-md-8
//medium / m ==> col-md-6
//small / s ==> col-md-4
//xsmall / xs ==> col-md-2

function displayModal(url, size, title) {
    var jd = $.dialog({
        title: title,
        theme: 'bootstrap',
        columnClass: size,
        content: 'url:' + url,
        rtl: true,
        closeIcon: true,
        onContentReady: function () {
            $(this.$content.find('.modal-close')).on('click', function (event) {
                event.preventDefault();
                jd.close();
            });
        }
    });
}

function currentSidebarItem() {
    $("#sidebar li").removeClass("active");
    var path = window.location.pathname;
    if (path.length > 0) {
        var a = $("#sidebar a[href='" + path + "']");
        a.parents("li").addClass("active");
    }
}

$('.currency').autoNumeric('init', {
    mDec: '0'
});

$.autotab({ tabOnSelect: true });

$('.padnumber').autotab('filter', 'number');

$('.padnumber').focusout(function () {
    var num = $(this).val();
    var max = $(this).attr('maxlength');
    if (num !== "" && num.length < max) {
        var pre = max - num.length;
        var pad = "";
        for (var i = 0; i < pre; i++)
            pad += "0";

        $(this).val(pad + num);
    }
});

function resizeGrid() {
    var gridElement = $(".grid-fullheight").data("kendoGrid");
    if (gridElement) {
        gridElement.resize();
    }
}

$(document).ready(function () {
    currentSidebarItem();

    $('.date-picker').persianDatepicker({
        "initialValue": false,
        "observer": false,
        "format": "L",
        "responsive": true,
        "autoClose": true
    });

    $('.date-time-picker').persianDatepicker({
        "initialValue": false,
        "observer": false,
        "format": "L HH:mm",
        "responsive": true,
        "autoClose": true,
        "timePicker": {
            "enabled": true,
            "step": 1,
            "hour": {
                "enabled": true,
                "step": null
            },
            "minute": {
                "enabled": true,
                "step": null
            },
            "second": {
                "enabled": false,
                "step": null
            },
            "meridian": {
                "enabled": false
            }
        }
    });

    $(function () {
        resizeGrid();
    });
});

$('body').on('click', '.btn-modal', function () {
    var url = $(this).data('url');
    var size = $(this).data('size');
    var title = $(this).data('title');

    var jd = $.dialog({
        title: title,
        theme: 'bootstrap',
        columnClass: size,
        content: 'url:' + url,
        closeIcon: true,
        rtl: true,
        onContentReady: function () {
            $(this.$content.find('.modal-close')).on('click', function (event) {
                event.preventDefault();
                jd.close();
            });
        }
    });
});  

$(window).resize(function () {
    resizeGrid();
});

$('body').tooltip({
    selector: '[data-toggle=tooltip]'
});

$(document).ready(function () {
    $('[data-toggle="popover"]').popover();
});


function changePass() {
    var url = '/Account/ChangePassword';
    displayModal(url, "s", "تغییر رمز عبور");
}

$(".theme-panel #sidebar_fixed").change(function (e) {
    var sendValue = '';
    var checkvalue = '';
    if ($('input[id="sidebar_fixed"]').is(':checked')) {
        sendValue = 'page-sidebar-fixed';
        checkvalue = 'true';
    }
    else {
        sendValue = '';
        checkvalue = 'false';
    }
    var formData = new FormData();
    formData.append('id', sendValue);
    formData.append('checkvalue', checkvalue);
    $.ajax({
        url: '/Admin/Dashboard/FixSidebarMenu',
        type: "post",
        data: formData,
        processData: false,
        contentType: false,
    }).done(function (data) {
        if (data.Code == 'ok') {
            toastr.success('اطلاعات با موفقیت بروزرسانی شد.', 'بروزرسانی');
        }
        else {
            toastr.error('', 'خطا در بروزرسانی');
        }
    });
    
})

$(".theme-panel #sidebar_light").change(function (e) {
    var sendValue = '';
    var checkvalue = '';
    if ($('input[id="sidebar_light"]').is(':checked')) {
        sendValue = '';
        checkvalue = 'true';
    }
    else {
        sendValue = 'sidebar-inverse';
        checkvalue = 'false';
    }
    var formData = new FormData();
    formData.append('id', sendValue);
    formData.append('checkvalue', checkvalue);
    $.ajax({
        url: '/Admin/Dashboard/SidebarMenu',
        type: "post",
        data: formData,
        processData: false,
        contentType: false,
    }).done(function (data) {
        if (data.Code == 'ok') {
            toastr.success('اطلاعات با موفقیت بروزرسانی شد.', 'بروزرسانی');
        }
        else {
            toastr.error('', 'خطا در بروزرسانی');
        }
    });
})

$(".theme-panel #header_fixed").change(function (e) {
    var sendValue = '';
    var checkvalue = '';
    if ($('input[id="header_fixed"]').is(':checked')) {
        sendValue = 'page-header-fixed';
        checkvalue = 'true';
    }
    else {
        sendValue = '';
        checkvalue = 'false';
    }
    var formData = new FormData();
    formData.append('id', sendValue);
    formData.append('checkvalue', checkvalue);
    $.ajax({
        url: '/Admin/Dashboard/FixHeader',
        type: "post",
        data: formData,
        processData: false,
        contentType: false,
    }).done(function (data) {
        if (data.Code == 'ok') {
            toastr.success('اطلاعات با موفقیت بروزرسانی شد.', 'بروزرسانی');
        }
        else {
            toastr.error('', 'خطا در بروزرسانی');
        }
    });
})

$(".theme-panel #header_dark").change(function (e) {
    var sendValue = '';
    var checkvalue = '';
    if ($('input[id="header_dark"]').is(':checked')) {
        sendValue = '';
        checkvalue = 'true';
    }
    else {
        sendValue = 'navbar-default';
        checkvalue = 'false';
    }
    var formData = new FormData();
    formData.append('id', sendValue);
    formData.append('checkvalue', checkvalue);
    $.ajax({
        url: '/Admin/Dashboard/HeaderClass',
        type: "post",
        data: formData,
        processData: false,
        contentType: false,
    }).done(function (data) {
        if (data.Code == 'ok') {
            toastr.success('اطلاعات با موفقیت بروزرسانی شد.', 'بروزرسانی');
        }
        else {
            toastr.error('', 'خطا در بروزرسانی');
        }
    });
})

$(document).on('click', 'button[data-click="reset-theme-setting"]', function () {
    $.ajax({
        url: '/Admin/Dashboard/ResetThemeSetting',
        type: "post",
        data: "",
        processData: false,
        contentType: false,
    }).done(function (data) {
        if (data.Code == 'ok') {
            toastr.success('اطلاعات با موفقیت بروزرسانی شد.', 'بروزرسانی');
        }
        else {
            toastr.error('', 'خطا در بروزرسانی');
        }
    });

})
