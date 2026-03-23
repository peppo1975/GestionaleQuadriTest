
async function sendHttpPost(link, object) {

    const response = await fetch(link, {
        method: "POST",
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ ...object })
    });

   // const data = await response.json();

    // return data;


    return response;
}

async function sendHttpGet(link, object) {

    let url = [];
    let toSend = "";

    await Object.keys(object).forEach(async (key) => {
        url.push(key + "=" + object[key]);
    });

    toSend = link + "?" + url.join("&");
    const response = await fetch(toSend);

    const data = await response.json();

    return data;
}


/*



       .then(async response => {
                    if (response.ok) {

                        let json = await response.json();

  
                    } else {
                        console.error("Errore nell'impostazione del cookie");
                    }
                })
                .catch(error => {
                    console.error("Errore nella richiesta:", error);
                });


*/

async function displayClass(classe, viewType) {

    let classeInput = document.getElementsByClassName(classe);

    for (let i = 0; i < classeInput.length; i++) {
        classeInput[i].style.display = viewType;
    }
}