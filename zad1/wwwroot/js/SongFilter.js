async function loadSongs() {

    // 1. Вземаме стойностите от полетата

    let search = document.getElementById("search").value;

    let release = document.getElementById("release").value;

    let sortOrder = document.getElementById("sortOrder").value;

    // 2. Подготвяме адреса на заявката

    let params = new URLSearchParams({

        search: search,

        release: release,

        sortOrder: sortOrder

    });

    // 3. Изпращаме заявката към контролера

    let response = await fetch(

        "/Song/GetFilteredSongs?" + params

    );

    // 4. Преобразуваме JSON отговора в JavaScript обекти

    let songs = await response.json();

    // 5. Изчистваме старите редове от таблицата

    let tbody = document.getElementById("songsTable");

    tbody.innerHTML = "";

    // 6. Добавяме ред за всеки намерен лекар

    songs.forEach(function (song) {

        let row = document.createElement("tr");
        [song.title, song.releaseYear, song.artistName].forEach(function (value) {
            let cell = document.createElement("td");
            cell.textContent = value ?? "";
            row.appendChild(cell);
        });

        // Колона с линкове за действия

        let actions = document.createElement("td");

        ["Edit", "Details", "Delete"].forEach(function (action, index) {

            if (index > 0) {

                actions.appendChild(document.createTextNode(" | "));

            }

            let link = document.createElement("a");

            link.href = "/Song/" + action + "/" + song.id;

            link.textContent = action;

            actions.appendChild(link);

        });

        row.appendChild(actions);

        tbody.appendChild(row);

    });

}

// Автоматично филтриране

document.getElementById("search")

    .addEventListener("input", loadSongs);

document.getElementById("release")

    .addEventListener("input", loadSongs);

document.getElementById("sortOrder")

    .addEventListener("change", loadSongs);

// Изчистване на филтрите

document.getElementById("clearFilters")

    .addEventListener("click", function () {

        document.getElementById("search").value = "";

        document.getElementById("release").value = "";

        document.getElementById("sortOrder").value = "title_asc";

        loadSongs();

    });
