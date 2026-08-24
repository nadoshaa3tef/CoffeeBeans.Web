document.addEventListener('DOMContentLoaded', function () {

    // ==== حساب فرق الدرج لحظياً (بدون reload) ====
    const drawerInput = document.getElementById('drawerActualAmount');
    const drawerResult = document.getElementById('drawerResult');

    if (drawerInput && drawerResult) {
        const expectedAmount = parseFloat(drawerResult.dataset.expected) || 0;

        drawerInput.addEventListener('input', function () {
            const actual = parseFloat(drawerInput.value);

            if (isNaN(actual)) {
                drawerResult.innerHTML = `المفروض يكون في الدرج: <strong>${expectedAmount.toFixed(2)}</strong> ج.م`;
                drawerResult.className = 'dc-drawer-result';
                return;
            }

            // الفرق = المبلغ الفعلي في الدرج − إجمالي المدفوع فعلياً
            const diff = actual - expectedAmount;

            if (diff === 0) {
                drawerResult.innerHTML = `✅ الدرج مطابق تماماً (${expectedAmount.toFixed(2)} ج.م)`;
                drawerResult.className = 'dc-drawer-result dc-match';
            } else if (diff > 0) {
                drawerResult.innerHTML = `🔺 فيه زيادة في الدرج بقيمة <strong>${diff.toFixed(2)}</strong> ج.م`;
                drawerResult.className = 'dc-drawer-result dc-surplus';
            } else {
                drawerResult.innerHTML = `🔻 فيه عجز في الدرج بقيمة <strong>${Math.abs(diff).toFixed(2)}</strong> ج.م`;
                drawerResult.className = 'dc-drawer-result dc-deficit';
            }
        });
    }

    // ==== مودال تفاصيل الأوردر ====
    const modalOverlay = document.getElementById('orderModalOverlay');
    const modalTitle = document.getElementById('orderModalTitle');
    const modalBody = document.getElementById('orderModalBody');
    const modalClose = document.getElementById('orderModalClose');

    function openModal() {
        modalOverlay.classList.add('active');
    }

    function closeModal() {
        modalOverlay.classList.remove('active');
    }

    if (modalClose) {
        modalClose.addEventListener('click', closeModal);
    }

    if (modalOverlay) {
        modalOverlay.addEventListener('click', function (e) {
            if (e.target === modalOverlay) closeModal();
        });
    }

    document.querySelectorAll('.btn-view-order').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const orderId = btn.getAttribute('data-id');

            modalTitle.textContent = 'جاري تحميل تفاصيل الطلب...';
            modalBody.innerHTML = '<p class="text-muted">جاري التحميل...</p>';
            openModal();

            fetch('/Dashboard/OrderDetailsJson?id=' + orderId)
                .then(function (res) {
                    if (!res.ok) throw new Error('فشل تحميل التفاصيل');
                    return res.json();
                })
                .then(function (order) {
                    modalTitle.textContent = 'تفاصيل الطلب رقم #' + order.dailyOrderNumber;

                    let itemsHtml = '';
                    order.items.forEach(function (item) {
                        itemsHtml += `
                            <div class="dc-modal-item-row">
                                <span>${item.name} × ${item.quantity}</span>
                                <span>${item.lineTotal.toFixed(2)} ج.م</span>
                            </div>
                        `;
                    });

                    modalBody.innerHTML = `
                        <div class="dc-modal-meta">
                            <div>الطاولة: ${order.tableNumber}</div>
                            <div>الوقت: ${new Date(order.orderDate).toLocaleString('ar-EG')}</div>
                        </div>
                        <hr />
                        <div class="dc-modal-items">
                            ${itemsHtml}
                        </div>
                        <hr />
                        <div class="dc-modal-totals">
                            <div><span>المجموع الفرعي</span><span>${order.subTotal.toFixed(2)}</span></div>
                            <div><span>الخدمة</span><span>${order.serviceAmount.toFixed(2)}</span></div>
                            <div><span>الإجمالي</span><span>${order.grandTotal.toFixed(2)}</span></div>
                            <div><span>المدفوع</span><span>${order.paidAmount.toFixed(2)}</span></div>
                            <div><span>المتبقي</span><span>${order.remainingAmount.toFixed(2)}</span></div>
                        </div>
                    `;
                })
                .catch(function () {
                    modalBody.innerHTML = '<p class="text-danger">حدث خطأ أثناء تحميل تفاصيل الطلب</p>';
                });
        });
    });

    // ==== زرار قفل الشيفت الآن ====
    const btnCloseShiftNow = document.getElementById('btnCloseShiftNow');
    if (btnCloseShiftNow) {
        btnCloseShiftNow.addEventListener('click', function () {
            if (!confirm('هل أنت متأكد من قفل هذا الشيفت؟ لن تقدر تفتح أوردرات جديدة عليه بعد كده.')) return;

            btnCloseShiftNow.disabled = true;
            btnCloseShiftNow.textContent = 'جاري القفل...';

            fetch('/Pos/CloseDay', { method: 'POST' })
                .then(function (res) {
                    if (!res.ok) throw new Error('فشل قفل الشيفت');
                    return res.json();
                })
                .then(function () {
                    location.reload();
                })
                .catch(function () {
                    alert('❌ حدث خطأ أثناء قفل الشيفت');
                    btnCloseShiftNow.disabled = false;
                    btnCloseShiftNow.textContent = '🔒 قفل الشيفت الآن';
                });
        });
    }
});