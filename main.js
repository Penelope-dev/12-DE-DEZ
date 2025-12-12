// function calculeseuIMC() {
//     const peso = parseFloat(document.getElementById("peso").value);
//     const altura = parseFloat(document.getElementById("altura").value);
//     const resultado = document.getElementById("resultado");

//     if (!peso || peso <= 0 || !altura || altura <= 0) {
//         resultado.style.color = "red";
//         resultado.textContent = "Por favor, digite valores válidos.";
//         return;
//     }

//     const imc = peso / (altura * altura);
//     let classificacao = "";

//     if (imc < 18.5) {
//         classificacao = "Faixa abaixo do peso recomendado";
//     } else if (imc < 25) {
//         classificacao = "Faixa de peso adequada";
//     } else if (imc < 30) {
//         classificacao = "Faixa de sobrepeso";
//     } else {
//         classificacao = "Faixa de obesidade";
//     }

//     resultado.style.color = "black";
//     resultado.textContent = `IMC: ${imc.toFixed(2)} — ${classificacao}`;
// }
