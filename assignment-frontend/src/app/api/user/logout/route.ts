import { revokeRefreshToken } from '@/lib/serverAuth';
import jwt from 'jsonwebtoken';

export async function POST(req: Request) {
  try {
    const cookieHeader = req.headers.get('cookie') || '';
    const match = cookieHeader.match(/refreshToken=([^;]+)/);
    if (match) {
      const token = match[1];
      try {
        const payload = jwt.verify(token, process.env.REFRESH_TOKEN_SECRET ?? 'dev_refresh_secret') as any;
        revokeRefreshToken(String(payload.sub));
      } catch {
        // ignore
      }
    }

    const clear = `refreshToken=; HttpOnly; Path=/; Max-Age=0; SameSite=Lax; ${
      process.env.NODE_ENV === 'production' ? 'Secure' : ''
    }`;
    const clearIndicator = `hasRefresh=; Path=/; Max-Age=0; SameSite=Lax; ${
      process.env.NODE_ENV === 'production' ? 'Secure' : ''
    }`;

    const headers = new Headers();
    headers.append('Set-Cookie', clear);
    headers.append('Set-Cookie', clearIndicator);
    return new Response(null, { status: 204, headers });
  } catch (err) {
    return new Response('Server error', { status: 500 });
  }
}
