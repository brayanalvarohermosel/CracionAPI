const data = [
    {
        id: 1,
        nombre: "Bruce Wayne",
        alias: "Batman",
        SuperPower: "ninguno",
        IsHero: true
    },
    {
        id: 2,
        nombre: "jack Napier",
        alias: "Joker",
        SuperPower: "ninguno",
        IsHero: false
    },
    {
        id: 3,
        nombre: "Clark Ken",
        alias: "Superman",
        SuperPower: "Vision de rayos X, super fuerza, volar, super velocidad...",
        IsHero: true
    },
    {
        id: 4,
        nombre: "Dick Grayson",
        alias: "Nightwing",
        SuperPower: "ninguno",
        IsHero: true
    },
    {
        id: 5,
        nombre: "Basil Kario",
        alias: "Clayface",
        SuperPower: "Cambio de forma, Fuerza y resistencia, Manipulación de la forma, Absorción y Clonación",
        IsHero: false
    },
    {
        id: 6,
        nombre: "Hal Jordan",
        alias: "Linterna Verde",
        SuperPower: "capacidad de volar, crear construcciones de energía sólida, atravesar objetos y volar en el espacio",
        IsHero: true
    },
    {
        id: 7,
        nombre: "Harleen Frances Quinzel",
        alias: "Harley Queen",
        SuperPower: "Ninguno",
        IsHero: false
    },
    {
        id: 8,
        nombre: "Barry Allen",
        alias: "Flash",
        SuperPower: "Super Velocidad",
        IsHero: true
    },
    {
        id: 9,
        nombre: "Eobard Thawne",
        alias: "Flash reverso",
        SuperPower: "Super velocidad",
        IsHero: false
    },
    {
        id: 10,
        nombre: "Pamela Lillian Isley",
        alias: "Poison Ivy",
        SuperPower: "control de plantas (cloroquinesis), control de feromonas, inmunidad a toxinas y la capacidad de producir toxinas potentes a través de su piel",
        IsHero: false
    },
];
const server = http.createServer((req, res) => {
    res.setHeader("Content-Type", "application/json");
    if (req.url === "/herosandvillans") {
        res.write(JSON.stringify(data));
        res.end();
    }
    else {
        res.write(JSON.stringify({ error: "Endpoint no encontrado" }));
        res.end();
    }
});
server.listen(3000, () => {
    console.log("API corriendo en http://localhost:3000/herosandvillans");
});