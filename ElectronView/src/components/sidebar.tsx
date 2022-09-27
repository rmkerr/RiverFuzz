import React, { useState } from 'react';
import { Link } from 'react-router-dom';
import {  Menu } from 'antd';
import { AppstoreOutlined, MailOutlined, SettingOutlined } from '@ant-design/icons';
import './sidebar.module.css'

const items = [
    {
      label: (
        <Link to="/">Hello1</Link>
      ),
      icon: <SettingOutlined />,
      key: 'hello1',
    },
    {
      label: (
        <Link to="/hello">Hello2</Link>
      ),
      icon: <SettingOutlined />,
      key: 'hello2',
    },
  ];

export default function Sidebar() {
    const [current, setCurrent] = useState('mail');
    return (
        <Menu selectedKeys={[current]} mode="horizontal" items={items} />
    );
}