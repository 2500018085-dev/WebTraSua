(function () {
    var nut = document.getElementById("nutThucDon");
    var khung = document.getElementById("khungThucDon");
    var o = document.getElementById("timMon");
    var thongBao = document.getElementById("khongThay");
    var cacDong = document.querySelectorAll("#bangMon tr");
    var moBoiTim = false;

    function datTrangThai(mo) {
        khung.classList.toggle("mo", mo);
        nut.classList.toggle("mo", mo);
        nut.setAttribute("aria-expanded", mo ? "true" : "false");
    }

    nut.addEventListener("click", function () {
        moBoiTim = false;
        datTrangThai(!khung.classList.contains("mo"));
    });

    function chuanHoa(s) {
        return s.toLowerCase()
            .normalize("NFD").replace(/[\u0300-\u036f]/g, "")
            .replace(/đ/g, "d").trim();
    }

    if (o) {
        o.addEventListener("input", function () {
            var tu = chuanHoa(o.value);
            var thay = 0;

            cacDong.forEach(function (dong) {
                if (dong.querySelector("th")) return;
                var khop = chuanHoa(dong.cells[0].textContent).indexOf(tu) !== -1;
                dong.style.display = khop ? "" : "none";
                if (khop) thay++;
            });

            thongBao.style.display = (thay === 0) ? "block" : "none";

            if (tu !== "" && !khung.classList.contains("mo")) {
                datTrangThai(true);
                moBoiTim = true;
            } else if (tu === "" && moBoiTim) {
                datTrangThai(false);
                moBoiTim = false;
            }
        });
    }
})();