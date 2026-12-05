# TH6 API and demo

Run the API using the [README](../README.md). Its HTTP base address is `http://localhost:5280`. Use Swagger at `/swagger` or run the named requests in [QTKD.Api.http](../src/QTKD.Api/QTKD.Api.http) in order. The examples below show selected response fields. IDs and generated numbers vary with each run.

## Endpoints

| Method | Path | Success response |
| --- | --- | --- |
| GET | `/api/customers` | `200` ordered customer list |
| POST | `/api/customers` | `201` active customer and detail URL in `Location` |
| GET | `/api/customers/{id}` | `200` customer detail |
| PUT | `/api/customers/{id}` | `200` updated customer |
| GET | `/api/contracts` | `200` ordered contract list |
| POST | `/api/contracts` | `201` draft contract and detail URL in `Location` |
| GET | `/api/contracts/{id}` | `200` contract detail |
| PUT | `/api/contracts/{id}` | `200` updated draft contract |
| POST | `/api/contracts/{id}/submit` | `200` contract in `PendingApproval` |
| GET | `/api/pricelists` | `200` price lists with their items |
| POST | `/api/pricelists` | `201` draft price list and detail URL in `Location` |
| GET | `/api/pricelists/{id}` | `200` price list with its items |
| GET | `/api/pricelists/{id}/items` | `200` service items in the list |
| POST | `/api/pricelists/{id}/items` | `201` service item and detail URL in `Location` |
| GET | `/api/pricelists/{id}/items/{itemId}` | `200` service item from that list |

`400 Bad Request` reports invalid requests and missing submit prerequisites in the `errors` object. `404 Not Found` identifies a missing route resource. `409 Conflict` identifies a disallowed contract state or a duplicate value. Unique tax codes are checked when supplied, and service-code uniqueness applies within each list.

## US03 request and response examples

1. **Create a customer.** Send `POST /api/customers` with the required profile fields. Copy the response `id` into the next request.

   ```json
   {"name":"Công ty Minh Phát (TH6 demo)","address":"123 Nguyễn Văn Linh, TP.HCM"}
   ```

   ```json
   {"id":"aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa","name":"Công ty Minh Phát (TH6 demo)","status":"Active"}
   ```

   For `PUT /api/customers/{id}`, supply the full editable profile and a status of `Active` or `Suspended`. Optional profile fields are `taxCode`, `representative`, and `contactInfo`.

2. **Save the incomplete draft.** Send the customer ID to `POST /api/contracts`.

   ```json
   {"customerId":"aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa"}
   ```

   ```json
   {"id":"bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb","status":"Draft","startDate":null,"endDate":null,"attachmentRef":null}
   ```

3. **Try to submit the draft.** Send `POST /api/contracts/{id}/submit` with no request body. The API responds with `400` and the stored row stays in `Draft`.

   ```json
   {
     "status": 400,
     "detail": "CTR-02: The contract is not ready to submit.",
     "errors": {
       "startDate": ["Start date is required to submit."],
       "endDate": ["End date is required to submit."],
       "attachmentRef": ["An attachment reference is required to submit."]
     }
   }
   ```

4. **Complete the draft.** Send `PUT /api/contracts/{id}` with the customer and all editable values you want to keep. Omitting an optional field clears it. Dates must either both be omitted or form an ordered pair. The optional contract value is a nonnegative whole VND amount.

   ```json
   {
     "customerId": "aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa",
     "startDate": "2027-01-01",
     "endDate": "2027-12-31",
     "value": 500000000,
     "serviceTerms": "Dịch vụ lưu kho",
     "attachmentRef": "docs/minh-phat-th6-draft.pdf"
   }
   ```

   The API returns `200` with the completed contract in `Draft`.

5. **Submit the completed draft.** Send the same bodyless submit request. The API returns `200` with the saved contract. Repeating the submit returns `409`.

   ```json
   {"id":"bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb","status":"PendingApproval","attachmentRef":"docs/minh-phat-th6-draft.pdf"}
   ```

   Check PostgreSQL before and after submission by substituting the ID from the contract response.

   ```sql
   SELECT "Id", "ContractNo", "Status", "StartDate", "EndDate", "AttachmentRef", "UpdatedAt"
   FROM "Contracts"
   WHERE "Id" = '<contract-id>'::uuid;
   ```

## Pricing example

Send `POST /api/pricelists` to create a list. The response is `201` with its generated ID, `status: "Draft"`, and `items: []`.

```json
{"name":"Bảng giá lưu kho","effectiveDate":"2027-01-01","expiryDate":"2027-12-31"}
```

Send `POST /api/pricelists/{id}/items` with the price-list ID in the URL. The API returns `201` with the item and its `Location`. The item also appears in the list detail.

```json
{"serviceCode":"SVC-STORE-DAY","serviceName":"Lưu kho","unit":"Ngày/Container","unitPrice":250000}
```

## Rule traceability

| Rule | API behavior | Implementation |
| --- | --- | --- |
| US03 | Create a draft, correct missing fields, submit it, and read back `PendingApproval`. A repeat submit returns `409` without another write. | `Create`, `Update`, and `Submit` in [ContractsController](../src/QTKD.Api/Controllers/ContractsController.cs). Row locks in [ContractRepository](../src/QTKD.Api/Repositories/ContractRepository.cs). |
| CTR-01 | Edit only `Draft` or `RevisionRequested`. A saved revision returns to `Draft`. | `UpdateAsync` in [ContractService](../src/QTKD.Api/Services/ContractService.cs). |
| CTR-02 | Submit only a draft for an active customer with both dates in order and a nonblank attachment reference under the [TH6 demo assumption](#ctr-02-attachment-assumption). Failed validation leaves the contract unchanged. | `SubmitAsync` in [ContractService](../src/QTKD.Api/Services/ContractService.cs). |
| CTR-03 | Reject a write payload containing `status`. Submit sets only `PendingApproval`. | [SaveContractRequest](../src/QTKD.Api/DTOs/ContractDto.cs) and `SubmitAsync` in [ContractService](../src/QTKD.Api/Services/ContractService.cs). |

The state change to `PendingApproval` simulates the approval handoff and is the final step in this version.

## CTR-02 attachment assumption

For the TH6 demo, one nonblank `attachmentRef` stands in for the required contract attachment. The API stores the reference as trimmed text. On submit, a missing or blank reference returns `400 Bad Request` with an `attachmentRef` error and leaves the contract in `Draft`. The check is limited to the reference text, so a placeholder such as `docs/minh-phat-th6-draft.pdf` satisfies this demo check without linking to an actual file.

Confirm these points against the Phase 1 US03 acceptance criteria before treating the demo assumption as the final CTR-02 rule.

- Which documents are mandatory, how many are required, and whether the list depends on the contract type.
- Whether a stored reference is sufficient or submission requires an uploaded file, and which checks apply to that file, such as existence, format, or contents.
- Which contract fields or terms must be present at submission, such as service terms or payment terms.
