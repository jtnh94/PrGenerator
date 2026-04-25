import { useState } from 'react';

function App() {
  const [prUrl, setPrUrl] = useState('');
  const [description, setDescription] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [copied, setCopied] = useState(false);

  const handleGenerate = async () => {
    setLoading(true);
    setError('');
    setDescription('');

    try {
      const response = await fetch('http://localhost:5012/generate', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ prUrl })
      });

      const data = await response.json();
      if(!response.ok) throw new Error(data.error || 'Something went wrong');
      setDescription(data.description);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleCopy = () => {
    navigator.clipboard.writeText(description);
    setCopied(true);
    setTimeout(() => setCopied(false), 2000);
  };

  return (
    <div style={{ maxWidth: 720, margin: '60px auto', fontFamily: 'sans-serif', padding: '0 20px' }}>
      <h1>PR Desription Generator</h1>
      <p>Paste a public GitHub PR URL to geenerate a description using Gemini</p>

      <input
        type="text"
        value={prUrl}
        onChange={e => setPrUrl(e.target.value)}
        placeholder="https://github.com/owner/repo/pull/123"
        style={{ width: '100%', padding: 10, fontSize: 16, margingBottom: 12, boxSizing: 'border-box' }}
      />
      <button
        onClick={handleGenerate}
        disabled={loading || !prUrl}
        style={{ padding: '10px 24px', fontSize: 16, cursor: 'pointer' }}
      >
        {loading ? 'Generating...' : 'Generate Description'}
      </button>

      {error && <p style={{ color: 'red', marginTop: 16 }}>{error}</p>}

      {description && (
        <div style={{ marginTop: 32 }}>
          <h2>Generated Description</h2>
          <pre style={{
            background: 'f5f5f5', padding: 20, borderRadius: 6,
            whiteSpace: 'pre-wrap', lineHeight: 1.6, fontSize: 14
          }}>
            {description}
          </pre>
          <button onClick={handleCopy} style={{ padding: '8px 20px', fontSize: 14, marginTop: 8, cursor: 'pointer' }}>
            {copied ? 'Copied!' : 'Copy to Clipboard'}
          </button>
        </div>
      )}
    </div>
  );
}

export default App;
