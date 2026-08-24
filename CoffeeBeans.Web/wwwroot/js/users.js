$(function () {
    $('#btnSaveNewUser').on('click', function () {
        const payload = {
            username: $('#newUsername').val().trim(),
            password: $('#newPassword').val(),
            displayName: $('#newDisplayName').val().trim(),
            role: $('#newRole').val()
        };

        if (!payload.username || !payload.password || !payload.displayName) {
            alert('من فضلك أدخل كل البيانات المطلوبة');
            return;
        }

        $.ajax({
            url: '/Users/AddUser',
            type: 'POST',
            data: payload,
            success: function () { location.reload(); },
            error: function (xhr) { alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ')); }
        });
    });

    $(document).on('click', '.btn-edit-user', function () {
        $('#editUserId').val($(this).data('id'));
        $('#editDisplayName').val($(this).data('name'));
        $('#editRole').val($(this).data('role'));
        $('#editIsActive').prop('checked', $(this).data('active') === true || $(this).data('active') === 'true');
        $('#editNewPassword').val('');

        new bootstrap.Modal('#editUserModal').show();
    });

    $('#btnSaveEditUser').on('click', function () {
        const payload = {
            userId: $('#editUserId').val(),
            displayName: $('#editDisplayName').val().trim(),
            role: $('#editRole').val(),
            isActive: $('#editIsActive').is(':checked'),
            newPassword: $('#editNewPassword').val()
        };

        $.ajax({
            url: '/Users/EditUser',
            type: 'POST',
            data: payload,
            success: function () { location.reload(); },
            error: function (xhr) { alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ')); }
        });
    });

    $(document).on('click', '.btn-delete-user', function () {
        const userId = $(this).data('id');
        if (!confirm('هل أنت متأكد من حذف هذا المستخدم؟')) return;

        $.ajax({
            url: '/Users/DeleteUser',
            type: 'POST',
            data: { userId: userId },
            success: function (response) {
                if (response.softDeleted) alert('ℹ️ ' + response.message);
                location.reload();
            },
            error: function (xhr) { alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ')); }
        });
    });
});