// ListActivity.js - ฟีเจอร์สมัยใหม่ (ธีมสีแดง)

// ========== แปลงวันที่เป็น พ.ศ. ==========
function convertToThaiDate() {
    const dateElements = document.querySelectorAll('.thai-date');

    dateElements.forEach(element => {
        const dateValue = element.getAttribute('data-date');
        if (!dateValue) return;

        const date = new Date(dateValue);
        const day = date.getDate();
        const month = date.getMonth() + 1;
        const year = date.getFullYear() + 543;

        const thaiMonths = [
            'ม.ค.', 'ก.พ.', 'มี.ค.', 'เม.ย.', 'พ.ค.', 'มิ.ย.',
            'ก.ค.', 'ส.ค.', 'ก.ย.', 'ต.ค.', 'พ.ย.', 'ธ.ค.'
        ];

        element.textContent = `${day} ${thaiMonths[month - 1]} ${year}`;
    });
}

// ========== เพิ่ม Loading Animation ==========
function showLoading() {
    const loadingHTML = `
        <div id="loading-overlay" style="
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(255, 255, 255, 0.95);
            display: flex;
            justify-content: center;
            align-items: center;
            z-index: 9999;
        ">
            <div style="text-align: center;">
                <div class="spinner-border" role="status" style="width: 3rem; height: 3rem; color: #c00;">
                    <span class="visually-hidden">Loading...</span>
                </div>
                <p style="color: #6c757d; margin-top: 1rem; font-size: 1.1rem;">กำลังโหลด...</p>
            </div>
        </div>
    `;

    document.body.insertAdjacentHTML('beforeend', loadingHTML);
}

function hideLoading() {
    const loadingOverlay = document.getElementById('loading-overlay');
    if (loadingOverlay) {
        loadingOverlay.style.opacity = '0';
        setTimeout(() => loadingOverlay.remove(), 300);
    }
}

// ========== เพิ่ม Search/Filter Function ==========
function addSearchFilter() {
    const mainContent = document.querySelector('.main-content-list');
    const table = document.querySelector('.table-custom');

    if (!mainContent || !table) return;

    const searchHTML = `
        <div class="search-container">
            <input 
                type="text" 
                id="searchInput" 
                class="form-control" 
                placeholder="🔍 ค้นหากิจกรรม..."
            >
            <select id="filterType" class="form-select">
                <option value="">ทุกประเภท</option>
            </select>
        </div>
    `;

    table.insertAdjacentHTML('beforebegin', searchHTML);

    // เติมข้อมูลใน dropdown ประเภทการบริจาค
    const donationTypes = new Set();
    document.querySelectorAll('.table-custom tbody tr td:nth-child(5)').forEach(td => {
        const type = td.textContent.trim();
        if (type) donationTypes.add(type);
    });

    const filterSelect = document.getElementById('filterType');
    donationTypes.forEach(type => {
        const option = document.createElement('option');
        option.value = type;
        option.textContent = type;
        filterSelect.appendChild(option);
    });

    // Event listeners สำหรับค้นหาและกรอง
    const searchInput = document.getElementById('searchInput');
    const rows = document.querySelectorAll('.table-custom tbody tr');

    function filterTable() {
        const searchTerm = searchInput.value.toLowerCase();
        const filterType = filterSelect.value;
        let visibleCount = 0;

        rows.forEach(row => {
            const activityName = row.querySelector('td:nth-child(1)').textContent.toLowerCase();
            const location = row.querySelector('td:nth-child(4)').textContent.toLowerCase();
            const donationType = row.querySelector('td:nth-child(5)').textContent;

            const matchesSearch = activityName.includes(searchTerm) || location.includes(searchTerm);
            const matchesFilter = !filterType || donationType === filterType;

            if (matchesSearch && matchesFilter) {
                row.style.display = '';
                visibleCount++;
            } else {
                row.style.display = 'none';
            }
        });

        // แสดงข้อความถ้าไม่มีผลลัพธ์
        updateNoResultsMessage(visibleCount);
    }

    searchInput.addEventListener('input', filterTable);
    filterSelect.addEventListener('change', filterTable);
}

function updateNoResultsMessage(count) {
    const existingMsg = document.getElementById('noResultsMessage');
    if (existingMsg) existingMsg.remove();

    if (count === 0) {
        const table = document.querySelector('.table-custom');
        const messageHTML = `
            <div id="noResultsMessage">
                <i class="fas fa-search"></i>
                <p>ไม่พบกิจกรรมที่ค้นหา</p>
            </div>
        `;
        table.insertAdjacentHTML('afterend', messageHTML);
    }
}

// ========== เพิ่ม Count กิจกรรม ==========
function addActivityCount() {
    const tbody = document.querySelector('.table-custom tbody');
    if (!tbody) return;

    const rowCount = tbody.querySelectorAll('tr').length;
    const sectionTitle = document.querySelector('.section-title');

    if (sectionTitle) {
        const countBadge = document.createElement('span');
        countBadge.textContent = `${rowCount} กิจกรรม`;
        sectionTitle.appendChild(countBadge);
    }
}

// ========== เพิ่ม Confirmation สำหรับการ Logout ==========
function initLogoutConfirmation() {
    const logoutForm = document.querySelector('form[action*="Logout"]');
    if (!logoutForm) return;

    logoutForm.addEventListener('submit', function (e) {
        e.preventDefault();

        Swal.fire({
            title: 'ยืนยันการออกจากระบบ?',
            text: 'คุณต้องการออกจากระบบใช่หรือไม่?',
            icon: 'question',
            showCancelButton: true,
            confirmButtonColor: '#c00',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'ออกจากระบบ',
            cancelButtonText: 'ยกเลิก'
        }).then((result) => {
            if (result.isConfirmed) {
                showLoading();
                logoutForm.submit();
            }
        });
    });
}

// ========== เพิ่ม Keyboard Shortcuts ==========
function initKeyboardShortcuts() {
    document.addEventListener('keydown', function (e) {
        // Ctrl/Cmd + K = Focus Search
        if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
            e.preventDefault();
            const searchInput = document.getElementById('searchInput');
            if (searchInput) {
                searchInput.focus();
                searchInput.select();
            }
        }
    });
}

// ========== Initialize เมื่อหน้าเพจโหลดเสร็จ ==========
document.addEventListener('DOMContentLoaded', function () {
    // แสดง Loading
    showLoading();

    // Initialize ฟังก์ชันต่างๆ
    setTimeout(() => {
        convertToThaiDate();
        addSearchFilter();
        addActivityCount();
        initLogoutConfirmation();
        initKeyboardShortcuts();

        // ซ่อน Loading
        hideLoading();
    }, 500);
});

// ========== Export Functions ==========
window.listActivityHelpers = {
    convertToThaiDate,
    showLoading,
    hideLoading
};