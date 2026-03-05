import { ref } from 'vue';

function hasTokenCookie(): boolean {
  return document.cookie.split('; ').some(c => c.startsWith('token='))
}

const isLogin = ref(hasTokenCookie());
const userRole = ref(localStorage.getItem('role'));

export function useAuth() {

  const updateLoginStatus = () => {
    isLogin.value = hasTokenCookie();
    userRole.value = localStorage.getItem('role');
  };

  const logout = (router: any) => {
    document.cookie = 'token=; path=/; max-age=0'
    localStorage.removeItem('role')
    updateLoginStatus()
    router.push('/login')
}

  return { isLogin, userRole, updateLoginStatus, logout };
}
