namespace OttoBot

open System
open System.Runtime.InteropServices
open System.Text
open System.Text.RegularExpressions
open System.Threading.Tasks

open FSharp.Data
open FSharp.Data.JsonExtensions
open NetCord.Rest
open NetCord.Services.ApplicationCommands

open OttoBot.Helpers

type ChartTimePeriod =
    | Day = 0
    | Week = 1

type AvcodesLookup =
    | Name = 0
    | ICAO = 1
    | IATA = 2

type Module() =
    inherit ApplicationCommandModule<ApplicationCommandContext>()

    let rng = new Random()

    let httpHeaders =
        [
          // Microsoft Edge 12/2026
          ("User-Agent",
           "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36 Edg/159.0.0.0") ]

    [<SlashCommand("ping", "Run a welfare check!")>]
    member this.PingPong() : Task =
        task {
            let ping = this.Context.Client.Latency.Milliseconds

            return!
                $"Pong!\nSocket latency: {ping}ms"
                |> InteractionCallback.Message
                |> this.RespondAsync
        }

    [<SlashCommand("bob", "Write sPoNgEbOb tExT")>]
    member this.SpongeBob([<SlashCommandParameter(Description = "The text to transform")>] text: string) : Task =
        task {
            let (|Upper|Lower|NonAlpha|) c =
                let i = int c

                if i >= 65 && i < 91 then Upper
                else if i >= 97 && i < 123 then Lower
                else NonAlpha

            let alternate s =
                let rec _alternate isUpper (accum: StringBuilder) s =
                    match s with
                    | "" -> accum
                    | _ ->
                        let c = s.[0]

                        let first =
                            match c with
                            | Upper -> if isUpper then c else char (int c + 32)
                            | Lower -> if isUpper then char (int c - 32) else c
                            | NonAlpha -> c

                        let upper =
                            match c with
                            | Upper
                            | Lower -> not isUpper
                            | NonAlpha -> isUpper

                        _alternate upper (accum.Append(string first)) s.[1..]

                let sb = _alternate false (StringBuilder()) s
                sb.ToString()

            return! text |> alternate |> InteractionCallback.Message |> this.RespondAsync
        }

    [<SlashCommand("roll", "Roll an n-sided die")>]
    member this.Roll
        ([<SlashCommandParameter(Description = "The number of sides"); Optional; DefaultParameterValue(6u)>] sides: uint)
        : Task =
        task {
            let n = rng.Next(1, int sides)

            return!
                $"This {sides}-sided die rolls a **{n}**!"
                |> InteractionCallback.Message
                |> this.RespondAsync
        }

    [<SlashCommand("1984", "Literally...")>]
    member this.Orwell() : Task =
        task {
            let text =
                "**Literally...**
⠀⠀⠀⠀⠀⠀⠀⣠⡀⠀⠀⠀⠀⠀⠀⠀⠀⢰⠤⠤⣄⣀⡀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⢀⣾⣟⠳⢦⡀⠀⠀⠀⠀⠀⠀⢸⠀⠀⠀⠀⠉⠉⠉⠉⠉⠒⣲⡄
⠀⠀⠀⠀⠀⣿⣿⣿⡇⡇⡱⠲⢤⣀⠀⠀⠀⢸⠀⠀⠀1984⠀⣠⠴⠊⢹⠁
⠀⠀⠀⠀⠀⠘⢻⠓⠀⠉⣥⣀⣠⠞⠀⠀⠀⢸⠀⠀⠀⠀⢀⡴⠋⠀⠀⠀⢸⠀
⠀⠀⠀⠀⢀⣀⡾⣄⠀⠀⢳⠀⠀⠀⠀⠀⠀⢸⢠⡄⢀⡴⠁⠀⠀⠀⠀⠀⡞⠀
⠀⠀⠀⣠⢎⡉⢦⡀⠀⠀⡸⠀⠀⠀⠀⠀⢀⡼⣣⠧⡼⠀⠀⠀⠀⠀⠀⢠⠇⠀
⠀⢀⡔⠁⠀⠙⠢⢭⣢⡚⢣⠀⠀⠀⠀⠀⢀⣇⠁⢸⠁⠀⠀⠀⠀⠀⠀⢸⠀⠀
⠀⡞⠀⠀⠀⠀⠀⠀⠈⢫⡉⠀⠀⠀⠀⢠⢮⠈⡦⠋⠀⠀⠀⠀⠀⠀⠀⣸⠀⠀
⢀⠇⠀⠀⠀⠀⠀⠀⠀⠀⠙⢦⡀⣀⡴⠃⠀⡷⡇⢀⡴⠋⠉⠉⠙⠓⠒⠃⠀⠀
⢸⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠁⠀⠀⡼⠀⣷⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⡞⠀⠀⠀⠀⠀⠀⠀⣄⠀⠀⠀⠀⠀⠀⡰⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⢧⠀⠀⠀⠀⠀⠀⠀⠈⠣⣀⠀⠀⡰⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀"

            return! text |> InteractionCallback.Message |> this.RespondAsync
        }

    [<SlashCommand("ops", "Avengers, assemble!")>]
    member this.Ops
        ([<SlashCommandParameter(Description = "Your message"); Optional; DefaultParameterValue("")>] message: string)
        : Task =
        task {
            let text =
                "```
██████╗ ██████╗ ███████╗██████╗ ██╗██████╗ ██╗
██╔═══██╗██╔══██╗██╔════╝╚════██╗██║╚════██╗██║
██║   ██║██████╔╝███████╗  ▄███╔╝██║  ▄███╔╝██║
██║   ██║██╔═══╝ ╚════██║  ▀▀══╝ ╚═╝  ▀▀══╝ ╚═╝
╚██████╔╝██║     ███████║  ██╗   ██╗  ██╗   ██╗
╚═════╝ ╚═╝     ╚══════╝  ╚═╝   ╚═╝  ╚═╝   ╚═╝
```"

            return! text + message |> InteractionCallback.Message |> this.RespondAsync
        }

    [<SlashCommand("flights", "Create an arrivals board for a given airport")>]
    member this.Flights([<SlashCommandParameter(Description = "The ICAO code of the airport")>] icao: string) : Task =
        task {
            let parseFlight (row: HtmlNode) =
                let linkText (el: HtmlNode) =
                    match Seq.tryHead (el.CssSelect "a") with
                    | Some link -> link.InnerText()
                    | None -> ""

                let cells = row.CssSelect "td"

                if cells.Length = 6 then
                    Some(
                        Data
                            [ linkText cells.[0]
                              linkText cells.[1]
                              linkText cells.[2]
                              cells.[5].InnerText() ]
                    )
                else
                    None

            let parseAllFlights (doc: HtmlDocument) =
                match Seq.tryHead (doc.CssSelect ".airportBoard[data-type='arrivals']") with
                | Some table ->
                    let summary =
                        match Seq.tryHead (doc.CssSelect "h1") with
                        | Some head -> head.InnerText()
                        | None -> ""

                    // Header rows are nested in the <thead> element, while data rows are direct descendants.
                    let rows = Seq.filter (fun (el: HtmlNode) -> el.Name() = "tr") (table.Elements())
                    summary, Seq.choose parseFlight rows
                | None -> "No Data", Seq.empty

            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let! doc = HtmlDocument.AsyncLoad $"https://flightaware.com/live/airport/{icao}"
            let summary, flights = parseAllFlights doc

            let table =
                seq {
                    yield Data [ "Flight"; "Type"; "From"; "ETA" ]
                    yield Separator
                    yield! Seq.truncate 10 flights
                }
                |> makeTable "-" " | "

            return! $"{summary}:\n{table}" |> this.FollowupAsync
        }

    [<SlashCommand("metar", "Check the weather for a given airport")>]
    member this.Metar([<SlashCommandParameter(Description = "The ICAO code of the airport")>] icao: string) : Task =
        task {
            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let! response =
                Http.AsyncRequestString $"https://aviationweather.gov/api/data/metar?ids={icao}&format=decoded"

            let text = Regex.Replace(response, @"^  (\w+)", "  **$1**", RegexOptions.Multiline)

            return! text |> this.FollowupAsync
        }

    [<SlashCommand("airport", "Look up an airport by name or code")>]
    member this.Airport(query: string, by: AvcodesLookup) : Task =
        task {
            let formField =
                match by with
                | AvcodesLookup.ICAO -> "icaoapt"
                | AvcodesLookup.IATA -> "iataapt"
                | AvcodesLookup.Name
                | _ -> "aptname"

            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let! response =
                Http.AsyncRequestStream(
                    "https://www.avcodes.co.uk/aptcoderes.asp",
                    body = FormValues(Seq.singleton (formField, query))
                )

            let doc = HtmlDocument.Load response.ResponseStream

            let table =
                seq {
                    yield Data [ "Airport"; "ICAO"; "IATA"; "Country"; "Province" ]
                    yield Separator

                    yield!
                        doc.CssSelect "table"
                        |> Seq.truncate 10
                        |> Seq.map (fun t ->
                            let cells = t.CssSelect "td"

                            [ 1; 3; 2; 7; 6 ]
                            |> Seq.map (fun i ->
                                match cells.[i].InnerText().Split(":", 2) with
                                | [| _label; data |] -> data
                                | [| data |] -> data
                                | _ -> "")
                            |> Seq.map (fun s -> s.Trim())
                            |> Data)
                }
                |> makeTable "-" " | "

            return! $"Searched for \"**{query}**\":\n{table}" |> this.FollowupAsync
        }

    [<SlashCommand("airline", "Look up an airline by name or code")>]
    member this.Airline(query: string, by: AvcodesLookup) : Task =
        task {
            let formField =
                match by with
                | AvcodesLookup.ICAO -> "icaoairl"
                | AvcodesLookup.IATA -> "iataairl"
                | AvcodesLookup.Name
                | _ -> "airlname"

            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let! response =
                Http.AsyncRequestStream(
                    "https://www.avcodes.co.uk/airlcoderes.asp",
                    body = FormValues(Seq.singleton (formField, query))

                )

            let doc = HtmlDocument.Load response.ResponseStream

            let table =
                seq {
                    yield Data [ "Airline"; "Callsign"; "ICAO"; "IATA"; "Country" ]
                    yield Separator

                    yield!
                        doc.CssSelect "table"
                        |> Seq.truncate 10
                        |> Seq.map (fun t ->
                            let cells = t.CssSelect "td"

                            [ 0; 5; 4; 3; 8 ]
                            |> Seq.map (fun i ->
                                match cells.[i].InnerText().Split(":", 2) with
                                | [| _label; data |] -> data
                                | [| data |] -> data
                                | _ -> "")
                            |> Seq.map (fun s -> s.Trim())
                            |> Data)
                }
                |> makeTable "-" " | "

            return! $"Searched for \"**{query}**\":\n{table}" |> this.FollowupAsync
        }

    [<SlashCommand("stonk", "Tally your losses")>]
    member this.Stonk
        (
            [<SlashCommandParameter(Description = "The stock ticker; must be available on StockCharts")>] symbol: string,
            [<SlashCommandParameter(Description = "The time period for the chart");
              Optional;
              DefaultParameterValue(ChartTimePeriod.Day)>] period: ChartTimePeriod
        ) : Task =
        task {
            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let qs =
                [ "s", symbol
                  "p",
                  match period with
                  | ChartTimePeriod.Day -> "D"
                  | ChartTimePeriod.Week -> "W"
                  | _ -> "8"
                  "b", "5"
                  "g", "0"
                  "i", "t4881774440c"
                  "r", "1773428547671" ]

            let! response = Http.AsyncRequestStream("https://stockcharts.com/c-sc/sc", qs, httpHeaders)
            let chartStream = response.ResponseStream

            let! response =
                JsonValue.AsyncLoad
                    $"https://api.wsj.net/api/autocomplete/search?entitlementToken=cecc4267a0194af89ca343805a3e57af&q={symbol}"

            let description =
                match response?symbols with
                | JsonValue.Array results ->
                    match Array.tryHead results with
                    | Some first -> first?company.AsString()
                    | None -> ""
                | _ -> ""

            let attachment =
                AttachmentProperties($"{description}_{DateTime.UtcNow:yyyyMMdd_HHmm}_{period}.gif", chartStream)

            return!
                InteractionMessageProperties()
                    .WithContent($"**{symbol.ToUpperInvariant()}**: {description}")
                    .WithAttachments(Seq.singleton attachment)
                |> this.FollowupAsync
        }

    [<SlashCommand("vx", "Use a better embed for a Reddit, X, or TikTok post")>]
    member this.MakeVx([<SlashCommandParameter(Description = "The URL to vx-ify")>] url: string) : Task =
        task {
            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            // Follow any 302 redirects to the canonical URL to maximize cache hits.
            let! response = Http.AsyncRequest(url, [], httpHeaders)

            let redirect = Uri response.ResponseUrl

            let previewHost =
                redirect.Host
                |> _.ToLowerInvariant()
                |> fun host ->
                    let split = host.Split "."

                    match $"{split[split.Length - 2]}.{split[split.Length - 1]}" with
                    | "reddit.com" -> "vxreddit.com"
                    | "tiktok.com" -> "vxtiktok.com"
                    | "x.com"
                    | "twitter.com" -> "vxtwitter.com"
                    | _ -> host

            // Query strings are mostly useless. Just drop them.
            let visible = Uri(redirect, redirect.AbsolutePath)
            let preview = Uri(Uri $"https://{previewHost}", redirect.AbsolutePath)
            return! $"<{visible}> [.]({preview})" |> this.FollowupAsync
        }

    [<SlashCommand("vatbook", "Link a current bookings and events map on VATSIM Radar.")>]
    member this.VatsimBookings
        ([<SlashCommandParameter(Description = "Number of hours to look ahead"); Optional; DefaultParameterValue(12.)>] span:
            double)
        : Task =
        task {
            let start = DateTime.UtcNow
            let end_ = start.AddHours span

            return!
                $"<https://vatsim-radar.com/?start={toJsDate start}&end={toJsDate end_}>"
                |> InteractionCallback.Message
                |> this.RespondAsync
        }

    [<SlashCommand("gcmap", "Embed a Great Circle Mapper map with distance and time calculations.")>]
    member this.GreatCircleMap
        ([<SlashCommandParameter(Description = "The path to query GCM with")>] path: string)
        : Task =
        task {
            let! _ = InteractionCallback.DeferredMessage() |> this.RespondAsync

            let! response = Http.AsyncRequestStream $"http://www.gcmap.com/mapui?DU=nm&P={path}"
            let doc = HtmlDocument.Load response.ResponseStream

            let image =
                doc
                |> _.CssSelect("#map_image")
                |> Seq.tryHead
                |> Option.map _.Attribute("src")
                |> Option.map _.Value()
                |> Option.map (fun src -> "http://www.gcmap.com" + src)

            let text =
                doc
                |> _.CssSelect("#mdist")
                |> Seq.tryHead
                |> Option.map (fun distTable ->
                    let legsData =
                        distTable
                        |> _.CssSelect("tbody > tr")
                        |> Seq.choose (fun row ->
                            match row.CssSelect "td" with
                            | [ from; to_; _; _; hdg; _; dist ] ->
                                let cssSelectText (selector: string) (n: HtmlNode) =
                                    n
                                    |> _.CssSelect(selector)
                                    |> Seq.tryHead
                                    |> Option.map _.InnerText()
                                    |> Option.defaultValue ""

                                Some(
                                    Data
                                        [ from |> cssSelectText "a"
                                          to_ |> cssSelectText "a"
                                          hdg |> cssSelectText "span.show"
                                          dist.InnerText() ]
                                )
                            | _ -> None)

                    let legs =
                        seq {
                            yield Data [ "From"; "To"; "Hdg"; "Dist" ]
                            yield Separator
                            yield! legsData
                        }
                        |> makeTable "-" " | "

                    let totalStr =
                        distTable
                        |> _.CssSelect("tfoot td.d")
                        |> Seq.tryHead
                        |> Option.map _.InnerText()

                    let totalNm =
                        totalStr
                        |> Option.map _.Replace(",", "")
                        |> Option.map _.Replace(" nm", "")
                        |> Option.bind (fun s ->
                            try
                                s |> int |> Some
                            with :? FormatException ->
                                None)

                    let timeFor (knots: float) =
                        totalNm
                        |> Option.map (fun nmi ->
                            let hrs = float nmi / knots
                            let ts = TimeSpan(0, int (hrs * 60.), 0)
                            $"""%2d{uint ts.TotalHours}h {ts.ToString "mm"}m""")
                        |> Option.defaultValue ""

                    let times =
                        seq {
                            yield Data [ "Total distance"; totalStr |> Option.defaultValue "" ]
                            yield Separator
                            yield Data [ "Cessna 172"; timeFor 120 ]
                            yield Data [ "Bonanza G36"; timeFor 180 ]
                            yield Data [ "TBM 900"; timeFor 250 ]
                            yield Data [ "Citation CJ4"; timeFor 380 ]
                            yield Data [ "Airbus A320"; timeFor 450 ]
                            yield Data [ "Boeing 747"; timeFor 490 ]
                            yield Data [ "Concorde"; timeFor 1165 ]
                        }
                        |> makeTable "-" " | "

                    legs + times)

            return!
                match image, text with
                | Some image, Some text -> $"{image}\n{text}"
                | _ -> "Bad response from gcmap.com."
                |> this.FollowupAsync
        }
