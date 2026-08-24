$(function () {
    let cart = [];
    let lastSavedOrder = null;

    // ==== التبديل بين التصنيفات ====
    $('#categoryTabs .nav-link').on('click', function () {
        $('#categoryTabs .nav-link').removeClass('active');
        $(this).addClass('active');
        const categoryId = $(this).data('category');
        $('.item-card').hide();
        $('.item-card[data-category="' + categoryId + '"]').show();
    });

    const firstCategory = $('#categoryTabs .nav-link.active').data('category');
    $('.item-card').hide();
    $('.item-card[data-category="' + firstCategory + '"]').show();

    // ==== إضافة صنف للسلة ====
    $(document).on('click', '.item-card', function () {
        const itemId = parseInt($(this).data('id'));
        const name = $(this).data('name');
        const price = parseFloat($(this).data('price'));

        const existing = cart.find(x => x.itemId === itemId);
        if (existing) existing.quantity += 1;
        else cart.push({ itemId, name, price, quantity: 1 });

        renderCart();
    });

    $(document).on('click', '.qty-plus', function () {
        const itemId = parseInt($(this).closest('.cart-line').data('id'));
        const line = cart.find(x => x.itemId === itemId);
        if (line) line.quantity += 1;
        renderCart();
    });

    $(document).on('click', '.qty-minus', function () {
        const itemId = parseInt($(this).closest('.cart-line').data('id'));
        const line = cart.find(x => x.itemId === itemId);
        if (line) {
            line.quantity -= 1;
            if (line.quantity <= 0) cart = cart.filter(x => x.itemId !== itemId);
        }
        renderCart();
    });

    $(document).on('click', '.cart-line-remove', function () {
        const itemId = parseInt($(this).closest('.cart-line').data('id'));
        cart = cart.filter(x => x.itemId !== itemId);
        renderCart();
    });

    $('#serviceAmount').on('input', calculateTotals);

    $('#btnClearCart').on('click', function () {
        if (cart.length === 0) return;
        if (confirm('هل أنت متأكد من إفراغ الطلب الحالي؟')) clearCart();
    });

    function renderCart() {
        const $cartItems = $('#cartItems');

        if (cart.length === 0) {
            $cartItems.html('<div class="text-center text-muted mt-4" id="emptyCartMsg">لا يوجد أصناف بعد</div>');
            calculateTotals();
            return;
        }

        let html = '';
        cart.forEach(line => {
            const lineTotal = (line.price * line.quantity).toFixed(2);
            html += `
                <div class="cart-line d-flex justify-content-between align-items-center mb-2" data-id="${line.itemId}">
                    <div class="cart-line-name">${line.name}</div>
                    <div class="cart-line-qty d-flex align-items-center gap-2">
                        <button class="btn btn-sm btn-outline-secondary qty-minus">−</button>
                        <span>${line.quantity}</span>
                        <button class="btn btn-sm btn-outline-secondary qty-plus">+</button>
                    </div>
                    <div class="cart-line-total fw-bold">${lineTotal} ج.م</div>
                    <span class="cart-line-remove text-danger ms-2" style="cursor:pointer;">✕</span>
                </div>
            `;
        });

        $cartItems.html(html);
        calculateTotals();

        if (lastSavedOrder) {
            $('#btnPrint').prop('disabled', true);
            lastSavedOrder = null;
        }
    }

    // ==== الحساب بدون ضريبة نهائياً ====
    function calculateTotals() {
        const subTotal = cart.reduce((sum, line) => sum + (line.price * line.quantity), 0);
        const serviceAmount = parseFloat($('#serviceAmount').val()) || 0;
        const grandTotal = subTotal + serviceAmount;

        $('#subTotal').text(subTotal.toFixed(2));
        $('#grandTotal').text(grandTotal.toFixed(2));
    }

    function clearCart() {
        cart = [];
        renderCart();
        $('#serviceAmount').val(0);
        $('#tableSelect').val('');
    }

    // ==== فتح مودال تحديد المبلغ المدفوع ====
    $('#btnSaveOrder').on('click', function () {
        if (cart.length === 0) {
            alert('السلة فارغة، أضف أصنافاً أولاً');
            return;
        }

        const grandTotal = parseFloat($('#grandTotal').text());
        $('#paymentModalTotal').text(grandTotal.toFixed(2));
        $('#paidAmountInput').val('');

        // إعادة ضبط الحاوية لوضعها الأصلي (المتبقي)
        const $container = $('#remainingPreview').parent();
        $container.css({ 'background-color': '#fff3cd', 'color': '#856404', 'border': '1px solid #ffeeba' });
        $container.html('المتبقي: <span id="remainingPreview">' + grandTotal.toFixed(2) + '</span> ج.م');

        new bootstrap.Modal('#paymentTypeModal').show();
    });

    // ==== تحديث المتبقي/الباقي للعميل مباشرة أثناء الكتابة ====
    $(document).on('input keyup change paste', '#paidAmountInput', function () {
        updateRemainingPreview();
    });

    function updateRemainingPreview() {
        const grandTotal = parseFloat($('#grandTotal').text()) || 0;
        const rawValue = $('#paidAmountInput').val();
        let paid = parseFloat(rawValue);

        if (isNaN(paid) || paid < 0) paid = 0;

        const diff = paid - grandTotal;
        const $container = $('#remainingPreview').parent();

        if (diff > 0) {
            // العميل دفع زيادة -> عرض الباقي للعميل باللون الأخضر
            $container.css({ 'background-color': '#d4edda', 'color': '#155724', 'border': '1px solid #c3e6cb' });
            $container.html('الباقي للعميل: <span id="remainingPreview" class="fw-bold">' + diff.toFixed(2) + '</span> ج.م');
        } else if (diff < 0) {
            // ما زال هناك متبقي على العميل -> عرض باللون الأصفر
            const remaining = Math.abs(diff);
            $container.css({ 'background-color': '#fff3cd', 'color': '#856404', 'border': '1px solid #ffeeba' });
            $container.html('المتبقي: <span id="remainingPreview">' + remaining.toFixed(2) + '</span> ج.م');
        } else {
            // دفع المبلغ بالظبط
            $container.css({ 'background-color': '#fff3cd', 'color': '#856404', 'border': '1px solid #ffeeba' });
            $container.html('المتبقي: <span id="remainingPreview">0.00</span> ج.م');
        }
    }

    // ==== اختصارات سريعة ====
    $('#btnQuickFull').on('click', function () {
        const grandTotal = parseFloat($('#grandTotal').text());
        $('#paidAmountInput').val(grandTotal.toFixed(2));
        updateRemainingPreview();
    });

    $('#btnQuickNone').on('click', function () {
        $('#paidAmountInput').val(0);
        updateRemainingPreview();
    });

    // ==== تأكيد وحفظ الطلب بالمبلغ المكتوب ====
    $('#btnConfirmPayment').on('click', function () {
        const grandTotal = parseFloat($('#grandTotal').text());
        let paidAmount = parseFloat($('#paidAmountInput').val());

        if (isNaN(paidAmount) || paidAmount < 0) paidAmount = 0;

        // عند حفظ الطلب: إذا دفع العميل مبلغاً أكبر أو يساوي الإجمالي يُمثل الطلب كمدفوع بالكامل
        const actualPaidForBackend = paidAmount >= grandTotal ? grandTotal : paidAmount;

        submitOrder(actualPaidForBackend);
    });

    function submitOrder(paidAmount) {
        bootstrap.Modal.getInstance(document.getElementById('paymentTypeModal')).hide();

        const tableId = $('#tableSelect').val();
        const serviceAmount = parseFloat($('#serviceAmount').val()) || 0;
        const subTotal = parseFloat($('#subTotal').text());
        const grandTotal = parseFloat($('#grandTotal').text());

        const payload = {
            tableId: tableId ? parseInt(tableId) : null,
            serviceAmount: serviceAmount,
            paidAmount: paidAmount,
            items: cart.map(line => ({ itemId: line.itemId, quantity: line.quantity }))
        };

        $.ajax({
            url: '/Pos/SaveOrder',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(payload),
            success: function (response) {
                const tableName = tableId ? $('#tableSelect option:selected').text().trim() : "تيك أواي";

                lastSavedOrder = {
                    dailyOrderNumber: response.dailyOrderNumber,
                    tableName: tableName,
                    cashierName: response.cashierName, // <- تمت الإضافة هنا
                    orderDate: response.orderDate,
                    subTotal: subTotal,
                    serviceAmount: serviceAmount,
                    grandTotal: grandTotal,
                    paidAmount: response.paidAmount,
                    remainingAmount: response.remainingAmount,
                    paymentStatus: response.paymentStatus,
                    cartSnapshot: [...cart]
                };

                printReceiptTwice(lastSavedOrder);

                let statusMsg = '';
                if (response.paymentStatus === 'Paid') statusMsg = '✅ تم الدفع بالكامل';
                else if (response.paymentStatus === 'PartiallyPaid') statusMsg = `⚠️ متبقي ${response.remainingAmount.toFixed(2)} ج.م`;
                else statusMsg = '⏳ لم يتم الدفع بعد';

                alert(`تم حفظ الطلب رقم #${response.dailyOrderNumber} - ${statusMsg}`);

                clearCart();
                $('#btnPrint').prop('disabled', false);
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ أثناء حفظ الطلب'));
            }
        });
    }

    $('#btnPrint').on('click', function () {
        if (lastSavedOrder) printReceiptTwice(lastSavedOrder);
    });

    // ==== طباعة نسختين تلقائياً (عميل + بار) ====
    function printReceiptTwice(order) {
        printReceipt(order, 'نسخة العميل');
        setTimeout(() => {
            printReceipt(order, 'نسخة البار');
        }, 800);
    }

    function printReceipt(order, copyLabel) {
        const dateStr = new Date(order.orderDate).toLocaleString('ar-EG');

        let itemsHtml = '';
        order.cartSnapshot.forEach(line => {
            const total = (line.price * line.quantity).toFixed(2);
            itemsHtml += `
                <tr>
                    <td style="text-align:right; padding: 2px 0;">${line.name}</td>
                    <td style="text-align:center">${line.quantity}</td>
                    <td style="text-align:left">${total}</td>
                </tr>
            `;
        });

        let paymentInfoHtml = '';
        if (order.paymentStatus === 'PartiallyPaid') {
            paymentInfoHtml = `
                <div class="totals-row"><span>المدفوع:</span><span>${order.paidAmount.toFixed(2)} ج.م</span></div>
                <div class="totals-row" style="color:#c0392b; font-weight:bold;"><span>المتبقي:</span><span>${order.remainingAmount.toFixed(2)} ج.م</span></div>
            `;
        } else if (order.paymentStatus === 'Unpaid') {
            paymentInfoHtml = `<div class="totals-row" style="color:#c0392b; font-weight:bold;"><span>الحالة:</span><span>غير مدفوع (آجل)</span></div>`;
        }

        const receiptHtml = `
        <html dir="rtl" lang="ar">
        <head>
            <meta charset="utf-8" />
            <title>ريسيت #${order.dailyOrderNumber}</title>
            <style>
                @page { size: 80mm auto; margin: 0; }
                body {
                    width: 78mm;
                    font-family: 'Tahoma', sans-serif;
                    font-size: 12px;
                    margin: 0 auto;
                    padding: 8px;
                }
                .center { text-align: center; }
                .copy-label {
                    text-align:center; font-weight:bold; font-size: 11px;
                    border: 1px solid #000; padding: 2px; margin-bottom: 6px;
                }
                h1 { margin: 2px 0; font-size: 22px; letter-spacing: 2px; }
                h3 { margin: 2px 0; font-size: 13px; font-weight: normal; letter-spacing: 1px; }
                .order-num { font-size: 26px; font-weight: 800; text-align:center; margin: 6px 0; }
                hr { border: none; border-top: 1px dashed #000; margin: 6px 0; }
                table { width: 100%; border-collapse: collapse; font-size: 12px; }
                th { text-align: right; border-bottom: 1px solid #000; padding-bottom: 4px; }
                td { padding: 3px 0; }
                .totals-row { display: flex; justify-content: space-between; font-size: 12px; margin: 2px 0; }
                .grand { font-weight: bold; font-size: 14px; border-top: 1px solid #000; padding-top: 4px; }
                .tagline { font-size: 12px; font-weight: 600; margin-top: 10px; }
                .takeaway-box {
                    margin-top: 8px;
                    padding-top: 6px;
                    border-top: 1px dashed #000;
                }
                .takeaway-label {
                    font-size: 10px;
                    letter-spacing: 2px;
                    color: #555;
                    margin-bottom: 3px;
                }
                .takeaway-numbers {
                    font-size: 13px;
                    font-weight: 700;
                    direction: ltr;
                    unicode-bidi: bidi-override;
                }
            </style>
        </head>
        <body>
            <div class="copy-label">${copyLabel}</div>
            <div class="center">
                <h1>121</h1>
                <h3>SPECIALITY COFFEE</h3>
            </div>
            <hr />
            <div class="order-num">طلب رقم #${order.dailyOrderNumber}</div>
            <div>الطاولة: ${order.tableName}</div>
            <div>الكاشير: ${order.cashierName || '-'}</div> <!-- <- تمت الإضافة هنا -->
            <div>التاريخ: ${dateStr}</div>
            <hr />
            <table>
                <thead>
                    <tr>
                        <th style="text-align:right">الصنف</th>
                        <th style="text-align:center">العدد</th>
                        <th style="text-align:left">الإجمالي</th>
                    </tr>
                </thead>
                <tbody>${itemsHtml}</tbody>
            </table>
            <hr />
            <div class="totals-row"><span>المجموع الفرعي:</span><span>${order.subTotal.toFixed(2)} ج.م</span></div>
            <div class="totals-row"><span>الخدمة:</span><span>${order.serviceAmount.toFixed(2)} ج.م</span></div>
            <div class="totals-row grand"><span>الإجمالي:</span><span>${order.grandTotal.toFixed(2)} ج.م</span></div>
            ${paymentInfoHtml}
            <hr />
            <div class="center tagline">One Two One: It is Part of your day.</div>
            <div class="center takeaway-box">
                <div class="takeaway-label">TAKEAWAY</div>
                <div class="takeaway-numbers">01032558241</div>
                <div class="takeaway-numbers">01276232463</div>
            </div>
        </body>
        </html>
        `;

        const iframeId = 'printFrame_' + Date.now();
        const iframe = document.createElement('iframe');
        iframe.id = iframeId;
        iframe.style.position = 'fixed';
        iframe.style.right = '0';
        iframe.style.bottom = '0';
        iframe.style.width = '0';
        iframe.style.height = '0';
        iframe.style.border = 'none';
        document.body.appendChild(iframe);

        const doc = iframe.contentWindow.document;
        doc.open();
        doc.write(receiptHtml);
        doc.close();

        iframe.onload = function () {
            setTimeout(() => {
                iframe.contentWindow.focus();
                iframe.contentWindow.print();
                setTimeout(() => iframe.remove(), 1000);
            }, 200);
        };
    }

    // ==== الطلبات المفتوحة ====
    $('#btnOpenOrders').on('click', function () {
        new bootstrap.Modal('#openOrdersModal').show();
        loadOpenOrders();
    });

    function loadOpenOrders() {
        $.get('/Pos/OpenOrders', function (orders) {
            if (orders.length === 0) {
                $('#openOrdersList').html('<p class="text-center text-muted">لا يوجد طلبات مفتوحة حالياً</p>');
                return;
            }

            let html = '<table class="table"><thead><tr><th>#</th><th>الطاولة</th><th>الإجمالي</th><th>المدفوع</th><th>المتبقي</th><th>الحالة</th><th></th></tr></thead><tbody>';
            orders.forEach(o => {
                const statusText = o.paymentStatus === 'Unpaid' ? 'غير مدفوع' : 'مدفوع جزئياً';
                html += `
                    <tr>
                        <td>#${o.dailyOrderNumber}</td>
                        <td>${o.tableNumber}</td>
                        <td>${o.grandTotal.toFixed(2)}</td>
                        <td>${o.paidAmount.toFixed(2)}</td>
                        <td>${o.remainingAmount.toFixed(2)}</td>
                        <td>${statusText}</td>
                        <td><button class="btn btn-sm btn-success btn-complete-payment" data-id="${o.orderId}" data-remaining="${o.remainingAmount}">إكمال الدفع</button></td>
                    </tr>
                `;
            });
            html += '</tbody></table>';
            $('#openOrdersList').html(html);
        });
    }

    $(document).on('click', '.btn-complete-payment', function () {
        const orderId = $(this).data('id');
        const remaining = $(this).data('remaining');

        $('#completePaymentOrderId').val(orderId);
        $('#completePaymentRemaining').text(parseFloat(remaining).toFixed(2));
        $('#completePaymentAmount').val(remaining);

        bootstrap.Modal.getInstance(document.getElementById('openOrdersModal'))?.hide();
        new bootstrap.Modal('#completePaymentModal').show();
    });

    $('#btnConfirmCompletePayment').on('click', function () {
        const orderId = $('#completePaymentOrderId').val();
        const amount = parseFloat($('#completePaymentAmount').val());

        if (!amount || amount <= 0) {
            alert('من فضلك أدخل مبلغاً صحيحاً');
            return;
        }

        $.ajax({
            url: '/Pos/CompletePayment',
            type: 'POST',
            data: { orderId: orderId, amount: amount },
            success: function (response) {
                alert('✅ تم تسجيل الدفعة بنجاح');
                bootstrap.Modal.getInstance(document.getElementById('completePaymentModal')).hide();
            },
            error: function (xhr) {
                alert('❌ ' + (xhr.responseJSON?.message || 'حدث خطأ'));
            }
        });
    });

    // ==== إغلاق اليوم ====
    $('#btnCloseDay').on('click', function () {
        if (!confirm('هل أنت متأكد من إغلاق اليومية الحالية؟ سيبدأ رقم الطلبات من 1 تاني بعد كده.')) return;

        $.ajax({
            url: '/Pos/CloseDay',
            type: 'POST',
            success: function (response) {
                alert('✅ ' + response.message);
            },
            error: function () {
                alert('❌ حدث خطأ أثناء إغلاق اليومية');
            }
        });
    });
});