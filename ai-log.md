# 📝 AI-log

Här samlas övningar du har gjort och när de dokumenterades som färdiga. För kodövningarna kommer datumen från git-historiken; de anger datumet för respektive färdigställande-commit.

## ✅ Färdiga uppgifter

| Datum | Uppgift | Fokus | Underlag |
| --- | --- | --- | --- |
| 2026-11-06 | [Legacy payment gateway](exercises/01-refactor/legacy-payment-gateway/README.md) | Adapter | `79cae25` – LegacyPay Excercise done |
| 2026-11-06 | [Weather service wrappers](exercises/01-refactor/weather-service-wrappers/README.md) | Decorator | `a4e7fd6` – weather service wrappers done |
| 2026-11-06 | [Order notifications](exercises/01-refactor/order-notifications/README.md) | Observer | `7e99393` – order notificiations done |
| 2026-11-06 | [Shipping cost calculator](exercises/01-refactor/shipping-cost-calculator/README.md) | Strategy | `7da2b20` – shipping cost calculator done |
| 2026-11-06 | [Subscription reminders](exercises/01-refactor/subscription-reminders/README.md) | Dependency Injection (”DI injection”) | `9d8171f` – DI injection done |
| 2026-11-06 | [Pizza order builder](exercises/04-build-from-scratch/pizza-order-builder/README.md) | Builder | `1ec43a6` – pizzas done |
| 2026-11-10 | [Pattern or plain code?](exercises/03-pick-the-pattern/pattern-or-plain-code/README.md) | Bedöma när ett pattern behövs, YAGNI och Open/Closed Principle | Scenario 1, 4, 5 och 8 diskuterades i chatten. Du bekräftade att även resterande frågor redan är gjorda; hela övningen är färdig. |
| 2026-11-10 | [Competing patterns](exercises/03-pick-the-pattern/competing-patterns/README.md) | Jämföra mönstrens syften och resonera om kombinationer och avvägningar | Alla sex scenarier genomgångna i chatten med svar, följdfrågor och återkoppling. |

## 💡 Reflektioner från Pattern or plain code?

- **Scenario 1 – Två rabatter:** En kort och stabil `if/else` behöver inte ersättas med Strategy utan ett konkret behov.
- **Scenario 4 – Mejltjänsten:** Ett interface kan vara motiverat för testbarhet även om produktionskoden bara har en implementation. Ordertjänsten kan utlösa ett mejl medan mejltjänsten hanterar hur det skickas.
- **Scenario 5 – Kundposten:** En konstruktor med obligatoriska värden och validerande värdeobjekt räcker här. Builder kan bli motiverat när konstruktionen faktiskt blir svåröverskådlig, men bör inte införas enbart för möjliga framtida behov.
- **Scenario 8 – Fakturaexporten:** Återkommande nya format och stora `case`-block talar för Strategy. En ny exportklass lämnar befintliga exportörer orörda, men behöver fortfarande kopplas till rätt format. Gemensam avrundningslogik kan delas om samma regler gäller för alla format.

## 🥊 Reflektioner från Competing patterns

- **Scenario 1 – Retry runt HTTP-anrop:** Decorator beskriver hur handlers lägger till beteende runt nästa handler; Chain of Responsibility betonar möjligheten att skicka vidare eller stoppa kedjan. Att hantera HTTP 503 med ett nytt försök innebär att nästa handler anropas igen. Ordningen styr omfattningen: `Retry → Logging → HTTP` loggar varje försök, medan `Logging → Retry → HTTP` loggar hela operationen. Authorization innanför retry körs vid varje försök, utanför en gång.
- **Scenario 2 – Moms per land:** Strategy kapslar in momsalgoritmen. Factory kan skapa rätt strategi om skapandet behöver samlas, men är inte automatiskt nödvändigt. Redan skapade strategier kan exempelvis väljas via en dictionary. Begreppet ”kundens land” behöver preciseras genom affärsregler innan urvalet kan implementeras; butik, kontoland och leveransland är inte självklart samma sak.
- **Scenario 3 – Efter att en order har lagts:** Den befintliga mediatorn är ett rimligt val om den stöder notifications till flera handlers. Lös koppling innebär inte automatisk felisolering: både events och mediator-handlers kan avbrytas av undantag beroende på implementation. Affärsregler avgör om restorder eller manuell hantering accepteras och vad som måste vara klart före notifieringen. Om översäljning är förbjuden krävs atomär lagerkontroll och reservation; enbart ordningen mellan handlers räcker inte.
- **Scenario 4 – Den gamla loggern:** Adapter översätter `ILogger<T>` till `CorpLog`, medan Decorator lägger till `CorrelationId` och behåller interfacet. Kedjan blir tjänst → decorator → adapter → CorpLog. Vid byte av loggbibliotek kan adaptern bytas medan decoratorn behålls.
- **Scenario 5 – Requests till ett externt API:** Builder kan göra varierande tillval tydliga och samla gemensamma standardvärden. Factory passar för återkommande, namngivna sätt att skapa färdigkonfigurerade requests och kan använda en Builder internt. En hjälpmetod eller en Factory ensam kan räcka; att requests byggs för hand visar inte i sig att Builder behövs.
- **Scenario 6 – Validering av alla requests:** HTTP-middleware omfattar bara HTTP-vägen. Pipeline behaviors omfattar alla requests som skickas genom mediatorn, även från bakgrundstjänsten. Gemensam validering placeras därför före handlern i mediatorns pipeline. HTTP-lagret översätter valideringsfel till HTTP 400; kökonsumenten hanterar samma fel enligt sina behov, exempelvis genom en felkö. Oförändrade ogiltiga indata motiverar normalt inte återförsök.

### 📝 Återkoppling på övningstexten

Du upplevde att scenario 6 inte tydligt beskrev skillnaden mellan HTTP-flödet och mediatorflödet. Uppdelningen blev tydligare med dessa två vägar:

- API → HTTP-middleware → mediator → pipeline behaviors → handler.
- Meddelandekö → bakgrundstjänst → mediator → pipeline behaviors → handler.
