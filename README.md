# PR Description Generator

A full-stack web tool that fetches a GitHub pull request diff and uses Google Gemini to automatically generate a structured PR description — including a summary, list of changes, and testing notes.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | C# / .NET 10 Web API (minimal API) |
| Frontend | React |
| LLM | Google Gemini API (gemini-2.5-flash-lite-preview) |
| GitHub Data | GitHub REST API |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js v18+](https://nodejs.org)
- A free Google Gemini API key from [aistudio.google.com](https://aistudio.google.com)

---

### Backend Setup

1. Navigate to the backend project folder:

```bash
cd PrGenerator
```

2. Create a Gemini API key if you do not have one yet.
3. Store your Gemini API key using .NET User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "Gemini:ApiKey" "YOUR_API_KEY_HERE"
```

3. Start the API:

```bash
dotnet run
```

The API will be available at `http://localhost:5xxx`.

---

### Frontend Setup

1. Navigate to the frontend folder:

```bash
cd pr-generator-ui
```

2. Install dependencies:

```bash
npm install
```

3. Start the dev server:

```bash
npm start
```

The app will be available at `http://localhost:3xxx`.

---

### Usage

1. Open `http://localhost:3xxx` in your browser
2. Paste any public GitHub PR URL (e.g. `https://github.com/owner/repo/pull/123`)
3. Click **Generate Description**
4. A generated description should appear