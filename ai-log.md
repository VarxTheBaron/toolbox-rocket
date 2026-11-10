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

## 💡 Reflektioner från Pattern or plain code?

- **Scenario 1 – Två rabatter:** En kort och stabil `if/else` behöver inte ersättas med Strategy utan ett konkret behov.
- **Scenario 4 – Mejltjänsten:** Ett interface kan vara motiverat för testbarhet även om produktionskoden bara har en implementation. Ordertjänsten kan utlösa ett mejl medan mejltjänsten hanterar hur det skickas.
- **Scenario 5 – Kundposten:** En konstruktor med obligatoriska värden och validerande värdeobjekt räcker här. Builder kan bli motiverat när konstruktionen faktiskt blir svåröverskådlig, men bör inte införas enbart för möjliga framtida behov.
- **Scenario 8 – Fakturaexporten:** Återkommande nya format och stora `case`-block talar för Strategy. En ny exportklass lämnar befintliga exportörer orörda, men behöver fortfarande kopplas till rätt format. Gemensam avrundningslogik kan delas om samma regler gäller för alla format.
