
class CicloLavoro {
    /**
     *
     */
    //azienda = {};

    constructor() {
        //alert("test");
        this.azienda = { 1: "Bticino", 2: "Secsun Quadri", 5: "Secsun Cabinati" };
        this.lista_quadri = document.createElement("lista_quadri");
        this.bticino_quadri_info = { nome_quadro: "", num_preventivo: "", num_ordine_bticino: "", odl: "" };
        this.secsun_quadri_info = { nome_quadro: "", identificativo_quadro: "", odl: "" };
        this.object_quadro = { ...this.bticino_quadri_info, ...this.secsun_quadri_info };

        this.bticino_info = { azienda: "", nome_commessa: "", commessa_bticino: "", data_ciclo_lavoro: "" };
        this.secsun_info = { azienda: "", nome_commessa: "", data_ciclo_lavoro: "" };
        this.object_azienda = { ...this.bticino_info, ...this.secsun_info, note: "" };
    }

    check_aziende() {
        let list_az = [1, 2, 5];
        let azienda = this.azienda;
        let list_check = document.getElementById("list_check");

        Object.keys(azienda).forEach(i => {
            console.log(i);
        })

        Object.keys(azienda).forEach(i => {
            let form_check = document.createElement("div");
            form_check.classList.add("form-check");
            let inputCheck = document.createElement("input");
            inputCheck.classList.add("form-check-input", "check_azienda");

            inputCheck.setAttribute("type", "radio");
            inputCheck.setAttribute("name", "flexRadioDefault");
            inputCheck.setAttribute("id", "flexRadioDefault" + i);
            inputCheck.setAttribute("azienda", i);

            let labelCheck = document.createElement("label");
            labelCheck.classList.add("form-check-label");
            labelCheck.setAttribute("for", "flexRadioDefault" + i);
            labelCheck.innerHTML = azienda[i];


            form_check.appendChild(inputCheck);
            form_check.appendChild(labelCheck);
            list_check.appendChild(form_check);
        });
    }

    odl_bticino() {
        let div_col = document.createElement("div");
        div_col.classList.add("col-lg-3");

        let label_odl = document.createElement("label");
        label_odl.classList.add("form-label");
        label_odl.innerHTML = "ODL/MATR. INIZIALE";

        let input_odl = document.createElement("input");
        input_odl.setAttribute("id", "odl-iniziale");
        input_odl.setAttribute("type", "number");
        input_odl.setAttribute("name", "odl-iniziale");
        input_odl.classList.add("form-control");

        div_col.appendChild(label_odl);
        div_col.appendChild(input_odl);




        return div_col;
    }

    odl_bticino_event() {
        let odl_iniziale = document.getElementById("odl-iniziale");
        let input_odl = document.getElementsByClassName("input-odl");
        odl_iniziale.addEventListener("keyup", (event) => {

            for (let i = 0; i < input_odl.length; i++) {
                input_odl[i].value = parseInt(odl_iniziale.value) + i;
            }
        });
    }

    commessa_bticino() {

        const d = new Date();
        let year = d.getFullYear();

        let div_col = document.createElement("div");
        div_col.classList.add("col-lg-3");

        let label_commessa = document.createElement("label");
        label_commessa.classList.add("form-label");
        label_commessa.innerHTML = "COMMESSA BTICINO";

        let div_input = document.createElement("div");
        div_input.classList.add("input-group");


        let span = document.createElement("span");
        span.classList.add("input-group-text");
        span.innerHTML = year.toString().substring(2, 4) + " /";



        let input = document.createElement("input");
        input.setAttribute("type", "number");
        input.setAttribute("valore", "commessa_bticino");
        input.setAttribute("name", "commessa_bticino");
        input.setAttribute("id", "commessa_bticino");
        input.classList.add("form-control", "info_commessa");

        div_input.appendChild(span);

        div_input.appendChild(input);
        div_col.appendChild(label_commessa);
        div_col.appendChild(div_input);
        return div_col;
    }

    data() {

        const formatted = new Date().toISOString().split('T')[0]

        let div_col = document.createElement("div");
        div_col.classList.add("col-lg-3");

        let label_data = document.createElement("label");
        label_data.classList.add("form-label");
        label_data.innerHTML = "DATA";

        let input_odl = document.createElement("input");
        input_odl.setAttribute("id", "data_ciclo_lavoro");
        input_odl.setAttribute("type", "date");
        input_odl.setAttribute("name", "data");
        input_odl.setAttribute("valore", "data");
        input_odl.classList.add("form-control", "info_commessa");
        input_odl.setAttribute("value", formatted);
        div_col.appendChild(label_data);
        div_col.appendChild(input_odl);
        return div_col;
    }



    tableQuadriGeneric(columns, azienda) {
        let table = document.createElement("table");
        let thead = document.createElement("thead");
        let tr = document.createElement("tr");
        columns.forEach((i, index) => {
            let th = document.createElement("th");
            th.innerHTML = i.label;
            if (index == 0) {
                th.style.width = "50px";
                th.style.textAlign = "center";
            }
            tr.appendChild(th);
        });



        thead.appendChild(tr);
        table.appendChild(thead);


        for (let j = 1; j <= 100; j++) {

            let r = document.createElement("tr");

            let c = 1;
            columns.forEach((i, index) => {
                let td = document.createElement("td");
                let input = document.createElement("input");
                input.setAttribute("type", "text");
                input.classList.add("form-control", "input-table");
                input.setAttribute("row", j);
                input.setAttribute("column", c);
                input.setAttribute("valore", i.valore);
                input.setAttribute("name", i.valore);
                input.style.color = "black";
                input.style.borderRadius = "0px";
                td.appendChild(input);

                if (index == 0) {
                    td.innerHTML = j;
                    td.style.textAlign = "center";
                }

                if (index == 1) {
                    input.classList.add("input-quadro");
                }

                if (index == columns.length - 1) { //odl
                    input.classList.add("input-odl");
                    input.setAttribute("readonly", "readonly");

                    switch (azienda) {
                        case "1": //BTICINO
                            input.value = j - 1;
                            break;
                        case "2": //SECSUN QUADRI
                        case "5": //SECSUN CABINATI
                            let row = j;
                            if (j < 10) {
                                row = "0" + j;
                            }
                            input.value = row;
                            break;
                    }

                }

                r.appendChild(td);
                c++;
            });

            table.appendChild(r);
        }



        table.classList.add("table", "table-bordered", "table-sm");
        table.style.borderColor = "black";
        table.style.borderWidth = "1px";
        table.style.borderStyle = "solid";


        lista_quadri.appendChild(table);


        const input_table = document.getElementsByClassName("input-table");

        for (let i = 0; i < input_table.length; i++) {

            input_table[i].addEventListener("focusin", (event) => {
                //event.target.style.background = "yellow";
            });

            input_table[i].addEventListener("focusout", (event) => {
                event.target.style.background = "";
            });

            input_table[i].addEventListener("keyup", (event) => {
                let key = event.code;
                let row = parseInt(event.target.getAttribute("row"));
                let column = parseInt(event.target.getAttribute("column"));
                let colInput = column - 2;
                let i;
                let focus = false;
                // input_table[row * columns.length + column - 1].focus();
                switch (key) {
                    case "Enter":
                        //i = (columns.length - 1) * row; //originariamente ENTER
                        i = (row - 1) * (columns.length - 1) + column - 1;
                        focus = true;
                        break;
                    case "ArrowDown":
                        // input_table[row * columns.length + column - 1].focus();
                        i = (columns.length - 1) * row + colInput;
                        focus = true;
                        break;
                    case "ArrowUp":
                        i = (columns.length - 1) * (row - 2) + colInput;
                        focus = true;
                        break;
                    case "ArrowRight":
                        i = (row - 1) * (columns.length - 1) + column - 1;
                        focus = true;

                        break;
                    case "ArrowLeft":
                        i = (row - 1) * (columns.length - 1) + column - 1 - 2;
                        focus = true;
                        break;
                    default:
                        //this.compila_odl(columns.length, column, row, azienda, input_table);
                        break;
                }

                if (focus) {

                    //  if (i == (columns_length - 1) * (row - 1))

                    if (i == (columns.length - 1) * (row - 1) + columns.length - 2) {
                        switch (key) {
                            case "Enter":
                            case "ArrowRight":
                                i++;
                                break;
                            case "ArrowLeft":
                                i--;
                                break;
                        }

                    }

                    if (i == (columns.length - 1) * (row - 2) + columns.length - 2) {
                        switch (key) {
                            case "ArrowLeft":
                                i--;
                                break;
                        }

                    }


                    input_table[i].focus();
                    input_table[i].select();
                }
            })
        }



        setTimeout(() => {
            input_table[0].focus();
            //this.addRow(table,columns);
        }, 100);

        return table;
    }

    compila_odl(columns_length, column, row, azienda, input_table) {

        let i = 0;
        let i_odl = 0;

        if (column == 2) {
            i = (columns_length - 1) * (row - 1); //CASELLA INIZIALE
            i_odl = i + columns_length - 2; //CASELLA ODL
            console.log("i: " + i + " -- i_odl: " + i_odl);
        }

        switch (azienda) {
            case "1": //BTICINO
                row = row - 1;
                break;

            case "2": //SECSUN QUADRI
            case "5": //SECSUN CABINATI
                if (row < 10) {
                    row = "0" + row;
                }
                //input_table[i_odl].value = row;
                break;
        }

        input_table[i_odl].value = row;
    }

    inviaCicloLavoro() {

        let info_commessa = document.getElementsByClassName("info_commessa");
        for (let i = 0; i < info_commessa.length; i++) {
            let id = info_commessa[i].getAttribute("id");
            let valore = document.getElementById(id).value;
            this.object_azienda[id] = valore;
        }

        let input_table = document.getElementsByClassName("input-table");
        let quadri_list = [];
        let quadri_list_temp = {};

        for (let i = 0; i < input_table.length; i++) {



            let row = input_table[i].getAttribute("row");
            let name = input_table[i].getAttribute("name");
            let value = input_table[i].value;

            if (typeof quadri_list_temp[row] == 'undefined') {
                // your code here
                quadri_list_temp[row] = { ... this.object_quadro };

            }
            quadri_list_temp[row][name] = value;
        }

        Object.keys(quadri_list_temp).forEach(i => {
            if (quadri_list_temp[i].nome_quadro != "")
                quadri_list.push(quadri_list_temp[i]);
        });

        console.log(this.object_azienda);//azienda

        if (quadri_list.length > 0) {

            this.saveCicloLavoro(quadri_list, this.object_azienda)
                .then(response => {

                    console.log(response);
                    window.open(response.quadro, '_blank');
                    quadri_list = null;
                    this.object_azienda = null;
                    location.reload();
                })
                .catch(error => {
                    console.log(error);
                    console.error("Errore nella richiesta:", error);
                });
        }
        else {
            alert("Inserire almeno un quadro per salvare il ciclo di lavoro.");
            document.getElementById("invia_ciclo_lavoro").disabled = false;
        }

   



    }


    async saveCicloLavoro(quadri_list, object_azienda) {

        const response = await fetch("/CicloLavoro/Add", {
            method: "POST",
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ azienda: object_azienda, lista_quadri: quadri_list })
        });

        return await response.json();
    }

}
