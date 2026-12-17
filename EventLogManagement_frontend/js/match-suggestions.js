(function () {
  var API_URL = "http://localhost:5000/api/MatchData/month";
  var FIELDS = [
    { inputId: "v_rendszer", listId: "dl_versenyek", key: "competitionName" },
    { inputId: "hazai_csapat", listId: "dl_hazai", key: "homeTeam" },
    { inputId: "vendeg_csapat", listId: "dl_vendeg", key: "awayTeam" },
  ];
  var cache = {};

  function ensureDatalists() {
    FIELDS.forEach(function (f) {
      var input = document.getElementById(f.inputId);
      if (!input) return;
      if (!document.getElementById(f.listId)) {
        var dl = document.createElement("datalist");
        dl.id = f.listId;
        document.body.appendChild(dl);
      }
      input.setAttribute("list", f.listId);
    });
  }

  function fillDatalists(matches) {
    FIELDS.forEach(function (f) {
      var dl = document.getElementById(f.listId);
      if (!dl) return;
      var values = [];
      matches.forEach(function (m) {
        var v = (m[f.key] || "").trim();
        if (v && values.indexOf(v) === -1) values.push(v);
      });
      dl.innerHTML = "";
      values.forEach(function (v) {
        var opt = document.createElement("option");
        opt.value = v;
        dl.appendChild(opt);
      });
    });
  }

  function getYearMonth() {
    var dateInput = document.getElementById("m_datum");
    var m = dateInput && /^(\d{4})-(\d{2})/.exec(dateInput.value || "");
    if (m) return { year: parseInt(m[1], 10), month: parseInt(m[2], 10) };
    var now = new Date();
    return { year: now.getFullYear(), month: now.getMonth() + 1 };
  }

  async function loadSuggestions() {
    var ym = getYearMonth();
    var key = ym.year + "-" + ym.month;
    if (cache[key]) return fillDatalists(cache[key]);

    var token = localStorage.getItem("token");
    if (!token) return;
    try {
      var response = await fetch(
        API_URL + "?year=" + ym.year + "&month=" + ym.month,
        { headers: { Authorization: "Bearer " + token } },
      );
      if (!response.ok) return;
      var matches = await response.json();
      cache[key] = matches;
      fillDatalists(matches);
    } catch (err) {
      console.warn("Meccsjavaslatok nem tölthetők be:", err);
    }
  }

  document.addEventListener("DOMContentLoaded", function () {
    ensureDatalists();
    loadSuggestions();
    var dateInput = document.getElementById("m_datum");
    if (dateInput) dateInput.addEventListener("change", loadSuggestions);
  });
})();
