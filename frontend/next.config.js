// Headers de segurança das PÁGINAS do site. Os da API (CardGameStore/Program.cs, "Headers de
// segurança HTTP") só valem pro que a API responde: o nginx manda "/" direto pro Next
// (deploy/nginx/locations.conf), então as páginas precisam dos seus. Diferenças de propósito:
// - X-Frame-Options SAMEORIGIN (a API usa DENY): nada de fora embute o site; SAMEORIGIN deixa
//   uma moldura da própria loja (ex.: impressão) funcionar se um dia precisar.
// - Referrer-Policy strict-origin-when-cross-origin: link pra fora leva só o domínio, nunca o
//   caminho (que pode ter id de comanda/pedido).
// - Permissions-Policy: câmera e localização só pro próprio site — CameraScanner (código de
//   barras no PDV/estoque) e a trava de local da comanda (TravaLocalComanda, AbrirComandaPelaConta).
//   Microfone, pagamento pelo navegador e USB desligados (nada usa).
// - HSTS sem includeSubDomains/preload: não sabemos se todo subdomínio tem HTTPS; o navegador
//   ignora o header quando chega por HTTP (dev local).
// - SEM Content-Security-Policy por enquanto: o Next usa script inline, e o QR do Pix e as fotos
//   das cartas vêm de vários domínios. CSP em modo Report-Only ficou no BACKLOG.
const headersDeSeguranca = [
  { key: 'X-Content-Type-Options',    value: 'nosniff' },
  { key: 'X-Frame-Options',           value: 'SAMEORIGIN' },
  { key: 'Referrer-Policy',           value: 'strict-origin-when-cross-origin' },
  { key: 'Permissions-Policy',        value: 'camera=(self), geolocation=(self), microphone=(), payment=(), usb=()' },
  { key: 'Strict-Transport-Security', value: 'max-age=31536000' },
]

/** @type {import('next').NextConfig} */
const nextConfig = {
  // Necessário para o Dockerfile multi-stage copiar .next/standalone
  output: 'standalone',

  // Não anunciar "X-Powered-By: Next.js" (menos pista da pilha pra quem varre o site)
  poweredByHeader: false,

  async headers() {
    // Tudo menos o que é proxy pra API (em produção o nginx já manda /api e /uploads direto
    // pra ela; em dev o rewrite abaixo faz isso) — a API manda os headers dela.
    return [
      { source: '/((?!api/backend/|uploads/).*)', headers: headersDeSeguranca },
    ]
  },

  // Ignora erros de tipagem e linting DURANTE O BUILD para evitar que o Docker trave
  // devido a conflitos de versão do npm (ERESOLVE).
  eslint: {
    ignoreDuringBuilds: true,
  },
  typescript: {
    ignoreBuildErrors: true,
  },

  // Permite imagens de CDNs de TCG (Pokémon, Magic, etc.)
  images: {
    // Otimizador de imagens DESLIGADO de propósito: o /_next/image já teve falha crítica
    // de execução remota de código (Next 14; corrigida no 15.5.24) e nada aqui precisa
    // dele — as cartas já vêm otimizadas dos sites delas e o <Image> usa a URL original.
    // Fechado = menos superfície de ataque e menos CPU. O nginx também bloqueia a rota.
    unoptimized: true,
    remotePatterns: [
      { protocol: 'https', hostname: 'images.pokemontcg.io' },
      { protocol: 'https', hostname: 'assets.tcgdex.net' },
      { protocol: 'https', hostname: 'optcgapi.com' },
      { protocol: 'https', hostname: 'cards.scryfall.io' },
      { protocol: 'https', hostname: '**.apitcg.com' },
      { protocol: 'https', hostname: 'product-images.tcgplayer.com' },
      // Imagens de upload local (dev) e Oracle Cloud (produção)
      { protocol: 'http',  hostname: 'localhost' },
      // IP do servidor: configure UPLOAD_HOSTNAME no ambiente (ex: 193.123.45.67)
      ...(process.env.UPLOAD_HOSTNAME
        ? [{ protocol: 'https', hostname: process.env.UPLOAD_HOSTNAME }]
        : []),
    ],
  },
  // Proxy para a API em desenvolvimento (evita CORS)
  async rewrites() {
    const apiUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000'
    return [
      // Manual da Liguinha: página estática em public/manual (o PDF sai do mesmo HTML)
      { source: '/liga/manual', destination: '/manual/liguinha.html' },
      {
        source: '/api/backend/:path*',
        destination: `${apiUrl}/api/:path*`,
      },
      // Proxy de imagens: /uploads/xxx → API:5000/uploads/xxx
      // (imagens salvas no servidor da API, não no frontend)
      {
        source: '/uploads/:path*',
        destination: `${apiUrl}/uploads/:path*`,
      },
    ]
  },
}

module.exports = nextConfig
