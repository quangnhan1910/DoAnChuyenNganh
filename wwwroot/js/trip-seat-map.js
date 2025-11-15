// Quản lý sơ đồ ghế cho khách hàng
(function () {
    'use strict';

    const seatMap = document.getElementById('seat-map');
    if (!seatMap) return;

    const seatMapDataElement = document.getElementById('seat-map-data');
    if (!seatMapDataElement) return;

    const seatMapData = JSON.parse(seatMapDataElement.textContent);
    const tripPrice = parseFloat(seatMapDataElement.dataset.tripPrice);
    const seatCount = parseInt(seatMapDataElement.dataset.seatCount);
    const selectedSeats = [];

    function formatPrice(price) {
        return price.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ".") + " VNĐ";
    }

    function updateTotalPrice() {
        const quantity = selectedSeats.length;
        const total = tripPrice * quantity;
        
        // Cập nhật cho trang Details
        const totalPriceEl = document.getElementById('totalPrice');
        if (totalPriceEl) {
            totalPriceEl.textContent = formatPrice(total);
        }
        
        const pricePerTicketEl = document.getElementById('pricePerTicket');
        if (pricePerTicketEl) {
            pricePerTicketEl.textContent = quantity > 0
                ? `Giá mỗi vé: ${formatPrice(tripPrice)} (x${quantity})`
                : `Giá mỗi vé: ${formatPrice(tripPrice)}`;
        }
        
        const selectedCountEl = document.getElementById('selectedCount');
        if (selectedCountEl) {
            selectedCountEl.textContent = quantity;
        }

        const seatsText = selectedSeats.map(s => s.code).join(', ');
        const selectedSeatsEl = document.getElementById('selectedSeats');
        if (selectedSeatsEl) {
            selectedSeatsEl.textContent = seatsText ? `(${seatsText})` : '';
        }

        const continuePaymentBtn = document.getElementById('continuePaymentBtn');
        if (continuePaymentBtn) {
            continuePaymentBtn.disabled = quantity === 0;
        }

        // Cập nhật cho trang Booking
        const ticketQuantityEl = document.getElementById('ticketQuantity');
        if (ticketQuantityEl) {
            ticketQuantityEl.textContent = quantity;
        }
        
        const totalPriceBookingEl = document.getElementById('totalPrice');
        if (totalPriceBookingEl && !totalPriceBookingEl.textContent.includes('Giá mỗi vé')) {
            totalPriceBookingEl.textContent = formatPrice(total);
        }
        
        const pricePerTicketBookingEl = document.getElementById('pricePerTicket');
        if (pricePerTicketBookingEl) {
            pricePerTicketBookingEl.textContent = formatPrice(tripPrice) + ' VNĐ';
        }
        
        const selectedSeatsTextEl = document.getElementById('selectedSeatsText');
        if (selectedSeatsTextEl) {
            selectedSeatsTextEl.textContent = seatsText ? `(${seatsText})` : '';
        }
        
        const seatIdsInput = document.getElementById('seatIdsInput');
        if (seatIdsInput) {
            seatIdsInput.value = selectedSeats.map(s => s.id).join(',');
        }
        
        const confirmBookingBtn = document.getElementById('confirmBookingBtn');
        if (confirmBookingBtn) {
            confirmBookingBtn.disabled = quantity === 0;
        }
    }

    function applySeatStyle(btn, status, isSelected) {
        btn.className = "btn btn-sm seat-btn";
        btn.style.width = "45px";
        btn.style.height = "38px";
        btn.style.textAlign = "center";
        btn.style.padding = "0.25rem 0";
        btn.style.fontSize = "0.75rem";
        btn.style.fontWeight = "500";
        btn.style.transition = "all 0.2s ease";
        btn.style.borderRadius = "4px";
        btn.style.cursor = "pointer";

        if (isSelected) {
            btn.classList.add("btn-success");
            btn.style.transform = "scale(1.05)";
            btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
        } else {
            switch (status) {
                case "Available":
                    btn.classList.add("btn-outline-primary");
                    btn.onmouseenter = function() {
                        if (!btn.disabled) {
                            this.style.transform = "scale(1.05)";
                            this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                        }
                    };
                    btn.onmouseleave = function() {
                        if (!btn.disabled) {
                            this.style.transform = "scale(1)";
                            this.style.boxShadow = "none";
                        }
                    };
                    break;
                case "Locked":
                    btn.classList.add("btn-secondary");
                    btn.disabled = true;
                    btn.style.opacity = "0.6";
                    btn.style.cursor = "not-allowed";
                    break;
                case "Sold":
                    btn.classList.add("btn-danger");
                    btn.disabled = true;
                    btn.style.opacity = "0.7";
                    btn.style.cursor = "not-allowed";
                    break;
                case "Selecting":
                    btn.classList.add("btn-success");
                    break;
            }
        }
    }

    function renderSeat45() {
        // Layout ghế 45 chỗ - mới
        const seat45Layout = [
            ["A4",  "A3",  null, "A2",  "A1"],
            ["A8",  "A7",  null, "A6",  "A5"],
            ["A12", "A11", null, "A10", "A9"],
            ["A16", "A15", null, "A14", "A13"],
            ["A20", "A19", null, "A18", "A17"],
            ["A24", "A23", null, "A22", "A21"],
            ["A28", "A27", null, "A26", "A25"],
            ["A32", "A31", null, "A30", "A29"],
            ["A36", "A35", null, "A34", "A33"],
            ["A40", "A39", null, "A38", "A37"],
            // Hàng cuối: 5 ghế liền
            ["A45", "A44", "A43", "A42", "A41"]
        ];

        // Container chính cho sơ đồ ghế
        const mapWrapper = document.createElement('div');
        mapWrapper.style.position = 'relative';
        mapWrapper.style.padding = '20px';
        mapWrapper.style.backgroundColor = '#f8f9fa';
        mapWrapper.style.borderRadius = '8px';
        mapWrapper.style.border = '1px solid #dee2e6';
        mapWrapper.style.maxWidth = '400px';
        mapWrapper.style.margin = '0 auto';

        // Header với thanh màn hình/lái xe
        const headerDiv = document.createElement('div');
        headerDiv.className = 'mb-3 text-center';
        headerDiv.innerHTML = `
            <div class="d-flex justify-content-center align-items-center mb-1">
                <div class="bg-secondary" style="width: 55%; height: 5px; border-radius: 999px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);"></div>
            </div>
            <small class="text-muted fw-semibold" style="font-size: 0.75rem;">
                🖥 Màn hình / Lái xe
            </small>
            <div class="mt-1"><strong class="text-primary">Sơ đồ xe ghế ngồi 45 chỗ</strong></div>
        `;
        mapWrapper.appendChild(headerDiv);

        // Container cho các hàng ghế
        const seatsContainer = document.createElement('div');
        seatsContainer.style.display = 'flex';
        seatsContainer.style.flexDirection = 'column';
        seatsContainer.style.alignItems = 'center';
        seatsContainer.style.gap = '6px';

        seat45Layout.forEach((row) => {
            const rowDiv = document.createElement('div');
            rowDiv.className = 'd-flex align-items-center';
            rowDiv.style.gap = '6px';
            rowDiv.style.marginBottom = '2px';

            row.forEach((code) => {
                if (code === null) {
                    // Lối đi
                    const aisleDiv = document.createElement('div');
                    aisleDiv.style.width = '20px';
                    aisleDiv.style.height = '38px';
                    aisleDiv.className = 'd-flex align-items-center justify-content-center';
                    aisleDiv.innerHTML = '<div class="text-muted" style="font-size: 18px; font-weight: 600;">│</div>';
                    rowDiv.appendChild(aisleDiv);
                } else {
                    const seat = seatMapData[code];
                    const btn = document.createElement('button');
                    btn.type = "button";
                    btn.textContent = code;
                    btn.className = "btn btn-sm";
                    btn.style.width = "54px";
                    btn.style.height = "38px";
                    btn.style.textAlign = "center";
                    btn.style.padding = "0.25rem 0";
                    btn.style.fontSize = "0.7rem";
                    btn.style.fontWeight = "500";
                    btn.style.transition = "all 0.2s ease";
                    btn.style.borderRadius = "6px";

                    if (seat) {
                        btn.dataset.seatId = seat.Id;
                        btn.dataset.seatCode = seat.SeatCode;
                        btn.dataset.status = seat.Status;

                        const isSelected = selectedSeats.some(s => s.id === seat.Id);

                        // Set màu và trạng thái
                        if (isSelected) {
                            btn.classList.add("btn-success");
                            btn.style.transform = "scale(1.05)";
                            btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                        } else {
                            switch (seat.Status) {
                                case "Available":
                                    btn.classList.add("btn-outline-primary");
                                    btn.style.cursor = "pointer";
                                    btn.onmouseenter = function() {
                                        this.style.transform = "scale(1.05)";
                                        this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                                    };
                                    btn.onmouseleave = function() {
                                        this.style.transform = "scale(1)";
                                        this.style.boxShadow = "none";
                                    };
                                    break;
                                case "Locked":
                                    btn.classList.add("btn-secondary");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.6";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Sold":
                                    btn.classList.add("btn-danger");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.7";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Selecting":
                                    btn.classList.add("btn-success");
                                    btn.style.cursor = "pointer";
                                    break;
                            }
                        }

                        if (seat.Status === "Available" || seat.Status === "Selecting") {
                            btn.addEventListener('click', () => {
                                const index = selectedSeats.findIndex(s => s.id === seat.Id);

                                if (index > -1) {
                                    selectedSeats.splice(index, 1);
                                    btn.className = "btn btn-sm btn-outline-primary";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1)";
                                    btn.style.boxShadow = "none";
                                } else {
                                    selectedSeats.push({ id: seat.Id, code: seat.SeatCode });
                                    btn.className = "btn btn-sm btn-success";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1.05)";
                                    btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                                }
                                updateTotalPrice();
                            });
                        }
                    } else {
                        btn.disabled = true;
                        btn.classList.add("btn-outline-secondary");
                        btn.style.opacity = "0.3";
                        btn.style.cursor = "not-allowed";
                    }

                    rowDiv.appendChild(btn);
                }
            });

            seatsContainer.appendChild(rowDiv);
        });

        mapWrapper.appendChild(seatsContainer);
        seatMap.appendChild(mapWrapper);
    }

    // Xử lý nút "Tiếp tục thanh toán"
    const continueBtn = document.getElementById('continuePaymentBtn');
    if (continueBtn) {
        continueBtn.addEventListener('click', function () {
            if (selectedSeats.length === 0) {
                alert('Vui lòng chọn ít nhất một ghế!');
                return;
            }
            const seatIds = selectedSeats.map(s => s.id).join(',');
            const bookingUrl = continueBtn.dataset.bookingUrl;
            window.location.href = bookingUrl + '?seatIds=' + seatIds;
        });
    }

    // Render xe giường nằm 45 chỗ (2 tầng) - 3 dãy ghế dọc + 2 lối đi
    function renderSleeper45() {
        // Tầng dưới: A1-A23 (không có A20) - 22 giường
        // 3 dãy dọc: [A1,A4,A7...A19] | [A2,A5,A8...A21] | [A3,A6,A9...A18,A22,A23]
        const lowerDeck = [
            // A1   |   A2   |   A3
            ["A1", null, "A2", null, "A3"],
            ["A4", null, "A5", null, "A6"],
            ["A7", null, "A8", null, "A9"],
            ["A10", null, "A11", null, "A12"],
            ["A13", null, "A14", null, "A15"],
            ["A16", null, "A17", null, "A18"],
            // Hàng cuối: A19 | A21 | A22 A23
            ["A19", null, "A21", "A22", "A23"]
        ];

        // Tầng trên: B1-B23 - 23 giường
        const upperDeck = [
            ["B1", null, "B2", null, "B3"],
            ["B4", null, "B5", null, "B6"],
            ["B7", null, "B8", null, "B9"],
            ["B10", null, "B11", null, "B12"],
            ["B13", null, "B14", null, "B15"],
            ["B16", null, "B17", null, "B18"],
            // Hàng cuối tầng trên: B19 B20 B21 B22 B23
            ["B19", "B20", "B21", "B22", "B23"]
        ];

        // Container chính cho sơ đồ giường
        const mapWrapper = document.createElement('div');
        mapWrapper.style.position = 'relative';
        mapWrapper.style.padding = '20px';
        mapWrapper.style.backgroundColor = '#f8f9fa';
        mapWrapper.style.borderRadius = '8px';
        mapWrapper.style.border = '1px solid #dee2e6';
        mapWrapper.style.maxWidth = '450px';
        mapWrapper.style.margin = '0 auto';

        // Render cả 2 tầng
        [
            {deck: "lower", label: "Tầng dưới (A)", layout: lowerDeck},
            {deck: "upper", label: "Tầng trên (B)", layout: upperDeck}
        ].forEach(({deck, label, layout}) => {
            const deckContainer = document.createElement('div');
            deckContainer.className = 'mb-4 p-3 border rounded';
            deckContainer.style.backgroundColor = '#ffffff';

            // Header cho tầng với thanh màn hình/lái xe
            const headerDiv = document.createElement('div');
            headerDiv.className = 'mb-2 text-center';
            headerDiv.innerHTML = `
                <div class="d-flex justify-content-center align-items-center mb-1">
                    <div class="bg-secondary" style="width: 55%; height: 5px; border-radius: 999px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);"></div>
                </div>
                <small class="text-muted fw-semibold" style="font-size: 0.75rem;">
                    🖥 Màn hình / Lái xe
                </small>
                <div class="mt-1"><strong class="text-primary">${label}</strong></div>
            `;
            deckContainer.appendChild(headerDiv);

            // Container cho các hàng giường
            const seatsContainer = document.createElement('div');
            seatsContainer.style.display = 'flex';
            seatsContainer.style.flexDirection = 'column';
            seatsContainer.style.alignItems = 'center';
            seatsContainer.style.gap = '6px';

            layout.forEach((row) => {
                const rowDiv = document.createElement('div');
                rowDiv.className = 'd-flex align-items-center';
                rowDiv.style.gap = '6px';
                rowDiv.style.marginBottom = '2px';

                row.forEach((code, cIdx) => {
                    if (code === null) {
                        // Lối đi
                        const spaceDiv = document.createElement('div');
                        spaceDiv.style.width = '20px';
                        spaceDiv.style.height = '38px';
                        spaceDiv.className = 'd-flex align-items-center justify-content-center';
                        spaceDiv.innerHTML = '<div class="text-muted" style="font-size: 18px; font-weight: 300;">│</div>';
                        rowDiv.appendChild(spaceDiv);
                    } else {
                        const seat = seatMapData[code];
                        const btn = document.createElement('button');
                        btn.type = "button";
                        btn.textContent = code;
                        btn.className = "btn btn-sm";
                        btn.style.width = "45px";
                        btn.style.height = "38px";
                        btn.style.textAlign = "center";
                        btn.style.padding = "0.25rem 0";
                        btn.style.fontSize = "0.75rem";
                        btn.style.fontWeight = "500";
                        btn.style.transition = "all 0.2s ease";
                        btn.style.borderRadius = "6px";

                        if (seat) {
                            btn.dataset.seatId = seat.Id;
                            btn.dataset.seatCode = seat.SeatCode;
                            btn.dataset.status = seat.Status;

                            const isSelected = selectedSeats.some(s => s.id === seat.Id);
                            
                            // Set màu và trạng thái
                            if (isSelected) {
                                btn.classList.add("btn-success");
                                btn.style.transform = "scale(1.05)";
                                btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                            } else {
                                switch (seat.Status) {
                                    case "Available":
                                        btn.classList.add("btn-outline-primary");
                                        btn.style.cursor = "pointer";
                                        btn.onmouseenter = function() {
                                            this.style.transform = "scale(1.05)";
                                            this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                                        };
                                        btn.onmouseleave = function() {
                                            this.style.transform = "scale(1)";
                                            this.style.boxShadow = "none";
                                        };
                                        break;
                                    case "Locked":
                                        btn.classList.add("btn-secondary");
                                        btn.disabled = true;
                                        btn.style.opacity = "0.6";
                                        btn.style.cursor = "not-allowed";
                                        break;
                                    case "Sold":
                                        btn.classList.add("btn-danger");
                                        btn.disabled = true;
                                        btn.style.opacity = "0.7";
                                        btn.style.cursor = "not-allowed";
                                        break;
                                    case "Selecting":
                                        btn.classList.add("btn-success");
                                        btn.style.cursor = "pointer";
                                        break;
                                }
                            }

                            if (seat.Status === "Available" || seat.Status === "Selecting") {
                                btn.addEventListener('click', () => {
                                    const index = selectedSeats.findIndex(s => s.id === seat.Id);
                                    
                                    if (index > -1) {
                                        selectedSeats.splice(index, 1);
                                        btn.className = "btn btn-sm btn-outline-primary";
                                        btn.style.width = "45px";
                                        btn.style.height = "38px";
                                        btn.style.transform = "scale(1)";
                                        btn.style.boxShadow = "none";
                                    } else {
                                        selectedSeats.push({ id: seat.Id, code: seat.SeatCode });
                                        btn.className = "btn btn-sm btn-success";
                                        btn.style.width = "45px";
                                        btn.style.height = "38px";
                                        btn.style.transform = "scale(1.05)";
                                        btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                                    }
                                    updateTotalPrice();
                                });
                            }
                        } else {
                            btn.disabled = true;
                            btn.classList.add("btn-outline-secondary");
                            btn.style.opacity = "0.3";
                            btn.style.cursor = "not-allowed";
                        }

                        rowDiv.appendChild(btn);
                    }
                });

                seatsContainer.appendChild(rowDiv);
            });

            deckContainer.appendChild(seatsContainer);
            mapWrapper.appendChild(deckContainer);
        });

        seatMap.appendChild(mapWrapper);
    }

    // Render 16 ghế ngồi (4 hàng + 1 hàng cuối, lối đi thay đổi theo hàng)
    function renderSeat16() {
        // Layout ghế 16 chỗ
        const seat16Layout = [
            // Hàng 1: A1 | A2 A3 (cột 2 là lối đi)
            ["A1", null, "A2", "A3"],
            // Hàng 2: A4 A5 A6 | (cột 4 là lối đi)
            ["A4", "A5", "A6", null],
            // Hàng 3: A7 A8 A9 | (cột 4 là lối đi)
            ["A7", "A8", "A9", null],
            // Hàng 4: A10 A11 A12 | (cột 4 là lối đi)
            ["A10", "A11", "A12", null],
            // Hàng cuối: 4 ghế liền
            ["A13", "A14", "A15", "A16"]
        ];

        // Container chính cho sơ đồ ghế
        const mapWrapper = document.createElement('div');
        mapWrapper.style.position = 'relative';
        mapWrapper.style.padding = '20px';
        mapWrapper.style.backgroundColor = '#f8f9fa';
        mapWrapper.style.borderRadius = '8px';
        mapWrapper.style.border = '1px solid #dee2e6';
        mapWrapper.style.maxWidth = '350px';
        mapWrapper.style.margin = '0 auto';

        // Header với thanh màn hình/lái xe
        const headerDiv = document.createElement('div');
        headerDiv.className = 'mb-3 text-center';
        headerDiv.innerHTML = `
            <div class="d-flex justify-content-center align-items-center mb-1">
                <div class="bg-secondary" style="width: 55%; height: 5px; border-radius: 999px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);"></div>
            </div>
            <small class="text-muted fw-semibold" style="font-size: 0.75rem;">
                🖥 Màn hình / Lái xe
            </small>
            <div class="mt-1"><strong class="text-primary">Sơ đồ xe ghế ngồi 16 chỗ</strong></div>
        `;
        mapWrapper.appendChild(headerDiv);

        // Container cho các hàng ghế
        const seatsContainer = document.createElement('div');
        seatsContainer.style.display = 'flex';
        seatsContainer.style.flexDirection = 'column';
        seatsContainer.style.alignItems = 'center';
        seatsContainer.style.gap = '6px';

        seat16Layout.forEach((row) => {
            const rowDiv = document.createElement('div');
            rowDiv.className = 'd-flex align-items-center';
            rowDiv.style.gap = '6px';
            rowDiv.style.marginBottom = '2px';

            row.forEach((code) => {
                if (code === null) {
                    // Lối đi
                    const aisleDiv = document.createElement('div');
                    aisleDiv.style.width = '18px';
                    aisleDiv.style.height = '36px';
                    aisleDiv.className = 'd-flex align-items-center justify-content-center';
                    aisleDiv.innerHTML = '<div class="text-muted" style="font-size: 18px; font-weight: 600;">│</div>';
                    rowDiv.appendChild(aisleDiv);
                } else {
                    const seat = seatMapData[code];
                    const btn = document.createElement('button');
                    btn.type = "button";
                    btn.textContent = code;
                    btn.className = "btn btn-sm";
                    btn.style.width = "50px";
                    btn.style.height = "36px";
                    btn.style.textAlign = "center";
                    btn.style.padding = "0.25rem 0";
                    btn.style.fontSize = "0.7rem";
                    btn.style.fontWeight = "500";
                    btn.style.transition = "all 0.2s ease";
                    btn.style.borderRadius = "6px";

                    if (seat) {
                        btn.dataset.seatId = seat.Id;
                        btn.dataset.seatCode = seat.SeatCode;
                        btn.dataset.status = seat.Status;

                        const isSelected = selectedSeats.some(s => s.id === seat.Id);

                        // Set màu và trạng thái
                        if (isSelected) {
                            btn.classList.add("btn-success");
                            btn.style.transform = "scale(1.05)";
                            btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                        } else {
                            switch (seat.Status) {
                                case "Available":
                                    btn.classList.add("btn-outline-primary");
                                    btn.style.cursor = "pointer";
                                    btn.onmouseenter = function() {
                                        this.style.transform = "scale(1.05)";
                                        this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                                    };
                                    btn.onmouseleave = function() {
                                        this.style.transform = "scale(1)";
                                        this.style.boxShadow = "none";
                                    };
                                    break;
                                case "Locked":
                                    btn.classList.add("btn-secondary");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.6";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Sold":
                                    btn.classList.add("btn-danger");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.7";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Selecting":
                                    btn.classList.add("btn-success");
                                    btn.style.cursor = "pointer";
                                    break;
                            }
                        }

                        if (seat.Status === "Available" || seat.Status === "Selecting") {
                            btn.addEventListener('click', () => {
                                const index = selectedSeats.findIndex(s => s.id === seat.Id);

                                if (index > -1) {
                                    selectedSeats.splice(index, 1);
                                    btn.className = "btn btn-sm btn-outline-primary";
                                    btn.style.width = "50px";
                                    btn.style.height = "36px";
                                    btn.style.transform = "scale(1)";
                                    btn.style.boxShadow = "none";
                                } else {
                                    selectedSeats.push({ id: seat.Id, code: seat.SeatCode });
                                    btn.className = "btn btn-sm btn-success";
                                    btn.style.width = "50px";
                                    btn.style.height = "36px";
                                    btn.style.transform = "scale(1.05)";
                                    btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                                }
                                updateTotalPrice();
                            });
                        }
                    } else {
                        btn.disabled = true;
                        btn.classList.add("btn-outline-secondary");
                        btn.style.opacity = "0.3";
                        btn.style.cursor = "not-allowed";
                    }

                    rowDiv.appendChild(btn);
                }
            });

            seatsContainer.appendChild(rowDiv);
        });

        mapWrapper.appendChild(seatsContainer);
        seatMap.appendChild(mapWrapper);
    }

    // Render 29 ghế ngồi (1 ghế tài xế + 7 hàng x 4 ghế)
    function renderSeat29() {
        // Layout ghế 29 chỗ
        const seat29Layout = [
            // Hàng 1: Ghế tài xế (A1 nằm phía trên A2)
            ["A1"],
            // 7 hàng còn lại: 2 trái + lối đi + 2 phải
            ["A2", "A3", null, "A4", "A5"],
            ["A6", "A7", null, "A8", "A9"],
            ["A10", "A11", null, "A12", "A13"],
            ["A14", "A15", null, "A16", "A17"],
            ["A18", "A19", null, "A20", "A21"],
            ["A22", "A23", null, "A24", "A25"],
            ["A26", "A27", null, "A28", "A29"]
        ];

        // Container chính cho sơ đồ ghế
        const mapWrapper = document.createElement('div');
        mapWrapper.style.position = 'relative';
        mapWrapper.style.padding = '20px';
        mapWrapper.style.backgroundColor = '#f8f9fa';
        mapWrapper.style.borderRadius = '8px';
        mapWrapper.style.border = '1px solid #dee2e6';
        mapWrapper.style.maxWidth = '400px';
        mapWrapper.style.margin = '0 auto';

        // Header với thanh màn hình/lái xe
        const headerDiv = document.createElement('div');
        headerDiv.className = 'mb-3 text-center';
        headerDiv.innerHTML = `
            <div class="d-flex justify-content-center align-items-center mb-1">
                <div class="bg-secondary" style="width: 55%; height: 5px; border-radius: 999px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);"></div>
            </div>
            <small class="text-muted fw-semibold" style="font-size: 0.75rem;">
                🖥 Màn hình / Lái xe
            </small>
            <div class="mt-1"><strong class="text-primary">Sơ đồ xe ghế ngồi 29 chỗ</strong></div>
        `;
        mapWrapper.appendChild(headerDiv);

        // Container cho các hàng ghế
        const seatsContainer = document.createElement('div');
        seatsContainer.style.display = 'flex';
        seatsContainer.style.flexDirection = 'column';
        seatsContainer.style.alignItems = 'center';
        seatsContainer.style.gap = '6px';

        seat29Layout.forEach((row, rowIdx) => {
            const rowDiv = document.createElement('div');
            rowDiv.className = 'd-flex align-items-center';
            rowDiv.style.gap = '6px';
            rowDiv.style.marginBottom = '2px';

            row.forEach((code, colIdx) => {
                if (code === null) {
                    // Lối đi (chỉ có ở các hàng từ hàng 2 trở đi, tại cột 2)
                    const aisleDiv = document.createElement('div');
                    aisleDiv.style.width = '20px';
                    aisleDiv.style.height = '38px';
                    aisleDiv.className = 'd-flex align-items-center justify-content-center';
                    aisleDiv.innerHTML = '<div class="text-muted" style="font-size: 18px; font-weight: 600;">│</div>';
                    rowDiv.appendChild(aisleDiv);
                } else {
                    const seat = seatMapData[code];
                    const btn = document.createElement('button');
                    btn.type = "button";
                    btn.textContent = code;
                    btn.className = "btn btn-sm";
                    btn.style.width = "54px";
                    btn.style.height = "38px";
                    btn.style.textAlign = "center";
                    btn.style.padding = "0.25rem 0";
                    btn.style.fontSize = "0.7rem";
                    btn.style.fontWeight = "500";
                    btn.style.transition = "all 0.2s ease";
                    btn.style.borderRadius = "6px";

                    if (seat) {
                        btn.dataset.seatId = seat.Id;
                        btn.dataset.seatCode = seat.SeatCode;
                        btn.dataset.status = seat.Status;

                        const isSelected = selectedSeats.some(s => s.id === seat.Id);

                        // Set màu và trạng thái
                        if (isSelected) {
                            btn.classList.add("btn-success");
                            btn.style.transform = "scale(1.05)";
                            btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                        } else {
                            switch (seat.Status) {
                                case "Available":
                                    btn.classList.add("btn-outline-primary");
                                    btn.style.cursor = "pointer";
                                    btn.onmouseenter = function() {
                                        this.style.transform = "scale(1.05)";
                                        this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                                    };
                                    btn.onmouseleave = function() {
                                        this.style.transform = "scale(1)";
                                        this.style.boxShadow = "none";
                                    };
                                    break;
                                case "Locked":
                                    btn.classList.add("btn-secondary");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.6";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Sold":
                                    btn.classList.add("btn-danger");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.7";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Selecting":
                                    btn.classList.add("btn-success");
                                    btn.style.cursor = "pointer";
                                    break;
                            }
                        }

                        if (seat.Status === "Available" || seat.Status === "Selecting") {
                            btn.addEventListener('click', () => {
                                const index = selectedSeats.findIndex(s => s.id === seat.Id);

                                if (index > -1) {
                                    selectedSeats.splice(index, 1);
                                    btn.className = "btn btn-sm btn-outline-primary";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1)";
                                    btn.style.boxShadow = "none";
                                } else {
                                    selectedSeats.push({ id: seat.Id, code: seat.SeatCode });
                                    btn.className = "btn btn-sm btn-success";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1.05)";
                                    btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                                }
                                updateTotalPrice();
                            });
                        }
                    } else {
                        btn.disabled = true;
                        btn.classList.add("btn-outline-secondary");
                        btn.style.opacity = "0.3";
                        btn.style.cursor = "not-allowed";
                    }

                    rowDiv.appendChild(btn);
                }
            });

            seatsContainer.appendChild(rowDiv);
        });

        mapWrapper.appendChild(seatsContainer);
        seatMap.appendChild(mapWrapper);
    }

    // Render Limousine 19 chỗ (18 ghế hành khách + 1 ghế tài xế)
    // Sơ đồ chỉ hiển thị 18 ghế cho khách: 6 hàng, mỗi hàng 2 ghế trái - lối đi - 1 ghế phải
    function renderLimo19() {
        // Layout: A1-A18 (6 hàng x 3 ghế hành khách, không bao gồm ghế tài xế)
        const limoLayout = [
            ["A1", "A2", null, "A3"],
            ["A4", "A5", null, "A6"],
            ["A7", "A8", null, "A9"],
            ["A10", "A11", null, "A12"],
            ["A13", "A14", null, "A15"],
            ["A16", "A17", null, "A18"]
        ];

        // Container chính cho sơ đồ Limousine
        const mapWrapper = document.createElement('div');
        mapWrapper.style.position = 'relative';
        mapWrapper.style.padding = '20px';
        mapWrapper.style.backgroundColor = '#f8f9fa';
        mapWrapper.style.borderRadius = '8px';
        mapWrapper.style.border = '1px solid #dee2e6';
        mapWrapper.style.maxWidth = '400px';
        mapWrapper.style.margin = '0 auto';

        // Header với thanh màn hình/lái xe (giống giường nằm)
        const headerDiv = document.createElement('div');
        headerDiv.className = 'mb-3 text-center';
        headerDiv.innerHTML = `
            <div class="d-flex justify-content-center align-items-center mb-1">
                <div class="bg-secondary" style="width: 55%; height: 5px; border-radius: 999px; box-shadow: 0 1px 3px rgba(0,0,0,0.1);"></div>
            </div>
            <small class="text-muted fw-semibold" style="font-size: 0.75rem;">
                🖥 Màn hình / Lái xe
            </small>
            <div class="mt-1"><strong class="text-primary">Sơ đồ xe Limousine</strong></div>
        `;
        mapWrapper.appendChild(headerDiv);

        // Container cho các hàng ghế
        const seatsContainer = document.createElement('div');
        seatsContainer.style.display = 'flex';
        seatsContainer.style.flexDirection = 'column';
        seatsContainer.style.alignItems = 'center';
        seatsContainer.style.gap = '6px';

        limoLayout.forEach((row) => {
            const rowDiv = document.createElement('div');
            rowDiv.className = 'd-flex align-items-center';
            rowDiv.style.gap = '6px';
            rowDiv.style.marginBottom = '2px';

            row.forEach((code) => {
                if (code === null) {
                    // Lối đi hoặc ô trống
                    const spaceDiv = document.createElement('div');
                    spaceDiv.style.width = '54px';
                    spaceDiv.style.height = '38px';
                    rowDiv.appendChild(spaceDiv);
                } else {
                    const seat = seatMapData[code];
                    const btn = document.createElement('button');
                    btn.type = "button";
                    btn.textContent = code;
                    btn.className = "btn btn-sm";
                    btn.style.width = "54px";
                    btn.style.height = "38px";
                    btn.style.textAlign = "center";
                    btn.style.padding = "0.25rem 0";
                    btn.style.fontSize = "0.75rem";
                    btn.style.fontWeight = "500";
                    btn.style.transition = "all 0.2s ease";
                    btn.style.borderRadius = "6px";

                    if (seat) {
                        btn.dataset.seatId = seat.Id;
                        btn.dataset.seatCode = seat.SeatCode;
                        btn.dataset.status = seat.Status;

                        const isSelected = selectedSeats.some(s => s.id === seat.Id);
                        
                        // Set màu và trạng thái
                        if (isSelected) {
                            btn.classList.add("btn-success");
                            btn.style.transform = "scale(1.05)";
                            btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                        } else {
                            switch (seat.Status) {
                                case "Available":
                                    btn.classList.add("btn-outline-primary");
                                    btn.style.cursor = "pointer";
                                    btn.onmouseenter = function() {
                                        this.style.transform = "scale(1.05)";
                                        this.style.boxShadow = "0 2px 4px rgba(0,0,0,0.15)";
                                    };
                                    btn.onmouseleave = function() {
                                        this.style.transform = "scale(1)";
                                        this.style.boxShadow = "none";
                                    };
                                    break;
                                case "Locked":
                                    btn.classList.add("btn-secondary");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.6";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Sold":
                                    btn.classList.add("btn-danger");
                                    btn.disabled = true;
                                    btn.style.opacity = "0.7";
                                    btn.style.cursor = "not-allowed";
                                    break;
                                case "Selecting":
                                    btn.classList.add("btn-success");
                                    btn.style.cursor = "pointer";
                                    break;
                            }
                        }

                        if (seat.Status === "Available" || seat.Status === "Selecting") {
                            btn.addEventListener('click', () => {
                                const index = selectedSeats.findIndex(s => s.id === seat.Id);
                                
                                if (index > -1) {
                                    selectedSeats.splice(index, 1);
                                    btn.className = "btn btn-sm btn-outline-primary";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1)";
                                    btn.style.boxShadow = "none";
                                } else {
                                    selectedSeats.push({ id: seat.Id, code: seat.SeatCode });
                                    btn.className = "btn btn-sm btn-success";
                                    btn.style.width = "54px";
                                    btn.style.height = "38px";
                                    btn.style.transform = "scale(1.05)";
                                    btn.style.boxShadow = "0 2px 4px rgba(0,0,0,0.2)";
                                }
                                updateTotalPrice();
                            });
                        }
                    } else {
                        btn.disabled = true;
                        btn.classList.add("btn-outline-secondary");
                        btn.style.opacity = "0.3";
                        btn.style.cursor = "not-allowed";
                    }

                    rowDiv.appendChild(btn);
                }
            });

            seatsContainer.appendChild(rowDiv);
        });

        mapWrapper.appendChild(seatsContainer);
        seatMap.appendChild(mapWrapper);
    }

    // Render sơ đồ ghế theo loại xe và số ghế
    const busType = seatMapDataElement.dataset.busType;
    
    console.log('=== DEBUG SEAT MAP ===');
    console.log('Bus Type:', busType);
    console.log('Seat Count:', seatCount);
    console.log('Seat Map Data:', seatMapData);
    
    if (busType === "Ghế ngồi" && seatCount === 16) {
        console.log('Rendering: Ghế ngồi 16 chỗ');
        renderSeat16();
    } else if (busType === "Ghế ngồi" && seatCount === 29) {
        console.log('Rendering: Ghế ngồi 29 chỗ');
        renderSeat29();
    } else if (busType === "Ghế ngồi" && seatCount === 45) {
        console.log('Rendering: Ghế ngồi 45 chỗ');
        renderSeat45();
    } else if (busType === "Giường nằm" && seatCount === 45) {
        console.log('Rendering: Giường nằm 45 chỗ');
        renderSleeper45();
    } else if (busType === "Limousine" && seatCount === 19) {
        console.log('Rendering: Limousine 19 chỗ (18 ghế hành khách)');
        renderLimo19();
    } else {
        console.log('No matching seat layout found!');
        console.log('Expected combinations:');
        console.log('- Ghế ngồi + 16 seats');
        console.log('- Ghế ngồi + 29 seats');
        console.log('- Ghế ngồi + 45 seats');
        console.log('- Giường nằm + 45 seats');
        console.log('- Limousine + 19 seats (18 passenger seats)');
    }

    // Khởi tạo giá
    updateTotalPrice();
    
    // Xử lý nút "Tiếp tục thanh toán" (chỉ có trong Details.cshtml)
    const continuePaymentBtn = document.getElementById('continuePaymentBtn');
    if (continuePaymentBtn) {
        continuePaymentBtn.addEventListener('click', function() {
            if (selectedSeats.length === 0) {
                alert('Vui lòng chọn ít nhất một ghế!');
                return;
            }
            
            const bookingUrl = continuePaymentBtn.dataset.bookingUrl;
            if (bookingUrl) {
                const seatIds = selectedSeats.map(s => s.id).join(',');
                window.location.href = bookingUrl + '?seatIds=' + seatIds;
            }
        });
    }
    
    // Expose selectedSeats và formatPrice để có thể sử dụng từ Booking.cshtml
    window.selectedSeats = selectedSeats;
    window.formatPrice = formatPrice;
    window.updateTotalPrice = updateTotalPrice;
    window.tripPrice = tripPrice;
    window.seats = seatMapData;
})();

