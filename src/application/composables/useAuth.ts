import { ref } from 'vue';

const isLogin = ref(!!localStorage.getItem('token'));

export function useAuth() {

  const updateLoginStatus = () => {
    isLogin.value = !!localStorage.getItem('token');
  };

  const logout = (router: any) => {
    localStorage.removeItem('token')
    updateLoginStatus()
    router.push('/login')
}

  return { isLogin, updateLoginStatus, logout };
}
