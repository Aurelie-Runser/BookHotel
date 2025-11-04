const LogoutFunction = (router: any) => {
    localStorage.removeItem('token')
    router.push('/login')
}

export default LogoutFunction
