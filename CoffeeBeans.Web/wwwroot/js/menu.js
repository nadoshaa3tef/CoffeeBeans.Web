$(function () {

    // ==== التبديل بين التابات ====
    $('#menuTabs .nav-link').on('click', function () {
        $('#menuTabs .nav-link').removeClass('active');
        $(this).addClass('active');

        const tab = $(this).data('tab');
        $('.tab-pane').addClass('d-none');
        $('#tab-' + tab).removeClass('d-none');
    });

    // ==================== التصنيفات ====================

    // إضافة تصنيف جديد
    $('#btnSaveNewCategory').on('click', function () {
        const name = $('#newCategoryName').val().trim();
        const order = parseInt($('#newCategoryOrder').val()) || 1;

        if (!name) {
            alert('من فضلك اكتب اسم التصنيف');
            return;
        }

        $.ajax({
            url: '/Menu/AddCategory',
            type: 'POST',
            data: { name: name, displayOrder: order },
            success: function () {
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // فتح مودال التعديل وتعبئة البيانات
    $(document).on('click', '.btn-edit-category', function () {
        $('#editCategoryId').val($(this).data('id'));
        $('#editCategoryName').val($(this).data('name'));
        $('#editCategoryOrder').val($(this).data('order'));
        $('#editCategoryActive').prop('checked', $(this).data('active') === true || $(this).data('active') === 'true');

        new bootstrap.Modal('#editCategoryModal').show();
    });

    // حفظ تعديل التصنيف
    $('#btnSaveEditCategory').on('click', function () {
        const payload = {
            categoryId: $('#editCategoryId').val(),
            name: $('#editCategoryName').val().trim(),
            displayOrder: parseInt($('#editCategoryOrder').val()) || 1,
            isActive: $('#editCategoryActive').is(':checked')
        };

        if (!payload.name) {
            alert('من فضلك اكتب اسم التصنيف');
            return;
        }

        $.ajax({
            url: '/Menu/EditCategory',
            type: 'POST',
            data: payload,
            success: function () {
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // حذف تصنيف
    $(document).on('click', '.btn-delete-category', function () {
        const categoryId = $(this).data('id');

        if (!confirm('هل أنت متأكد من حذف هذا التصنيف؟')) return;

        $.ajax({
            url: '/Menu/DeleteCategory',
            type: 'POST',
            data: { categoryId: categoryId },
            success: function () {
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // ==================== الأصناف ====================

    // إضافة صنف جديد
    $('#btnSaveNewItem').on('click', function () {
        const payload = {
            name: $('#newItemName').val().trim(),
            price: parseFloat($('#newItemPrice').val()),
            categoryId: $('#newItemCategory').val(),
            colorCode: $('#newItemColor').val()
        };

        if (!payload.name || !payload.price || payload.price <= 0) {
            alert('من فضلك أدخل بيانات صحيحة (الاسم والسعر)');
            return;
        }

        $.ajax({
            url: '/Menu/AddItem',
            type: 'POST',
            data: payload,
            success: function () {
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // فتح مودال تعديل الصنف وتعبئة البيانات
    $(document).on('click', '.btn-edit-item', function () {
        $('#editItemId').val($(this).data('id'));
        $('#editItemName').val($(this).data('name'));
        $('#editItemPrice').val($(this).data('price'));
        $('#editItemCategory').val($(this).data('category'));
        $('#editItemColor').val($(this).data('color'));
        $('#editItemAvailable').prop('checked', $(this).data('available') === true || $(this).data('available') === 'true');

        new bootstrap.Modal('#editItemModal').show();
    });

    // حفظ تعديل الصنف
    $('#btnSaveEditItem').on('click', function () {
        const payload = {
            itemId: $('#editItemId').val(),
            name: $('#editItemName').val().trim(),
            price: parseFloat($('#editItemPrice').val()),
            categoryId: $('#editItemCategory').val(),
            colorCode: $('#editItemColor').val(),
            isAvailable: $('#editItemAvailable').is(':checked')
        };

        if (!payload.name || !payload.price || payload.price <= 0) {
            alert('من فضلك أدخل بيانات صحيحة (الاسم والسعر)');
            return;
        }

        $.ajax({
            url: '/Menu/EditItem',
            type: 'POST',
            data: payload,
            success: function () {
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // حذف صنف
    $(document).on('click', '.btn-delete-item', function () {
        const itemId = $(this).data('id');

        if (!confirm('هل أنت متأكد من حذف هذا الصنف؟')) return;

        $.ajax({
            url: '/Menu/DeleteItem',
            type: 'POST',
            data: { itemId: itemId },
            success: function (response) {
                if (response.softDeleted) {
                    alert('ℹ️ ' + response.message);
                }
                location.reload();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

});